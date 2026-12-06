using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using HarmonyLib;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Generators.Loot;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services.InRaid;

namespace BlackDivision.Directorate;

/// <summary>
/// Janus stays locked until the player is level 10 and has the dossier, found in raid.
/// The Lab dossier spawn stays until Unsolicited Contact is complete.
/// The Reserve ledger spawn stays while Missing Inventory is accepted.
/// The Interchange equipment case stays while Professional Courtesy is accepted.
/// The Streets receipt stays while Loose Ends is accepted.
/// The Interchange transfer order stays while Information Asymmetry is accepted.
/// The Lighthouse flash drive stays while Radio Silence is accepted.
/// Loyalty stays at 1 until level 80, 15 reputation, and 100000 USD spent.
/// </summary>
[Injectable(typePriority: OnLoadOrder.PostLoad)]
public class ContactGate(SaveServer saves, ProfileHelper profiles, ISptLogger<ContactGate> log) : IOnLoad
{
    static SaveServer _saves = null!;
    static ProfileHelper _profiles = null!;
    static ISptLogger<ContactGate> _log = null!;

    public static readonly MongoId UnsolicitedContact = new("674b10c0a1b2c3d4e5f60710");
    public static readonly MongoId SecureLine = new("674b10c0a1b2c3d4e5f60712");
    public static readonly MongoId MissingInventory = new("674b10c0a1b2c3d4e5f60714");
    public static readonly MongoId ProfessionalCourtesy = new("674b10c0a1b2c3d4e5f60722");
    public static readonly MongoId LooseEnds = new("674b10c0a1b2c3d4e5f60724");
    public static readonly MongoId InformationAsymmetry = new("674b10c0a1b2c3d4e5f60726");
    public static readonly MongoId RadioSilence = new("674b10c0a1b2c3d4e5f60728");

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        _saves = saves;
        _profiles = profiles;
        _log = log;
        var opened = ApplyAll();
        if (opened > 0)
            log.Info($"Janus unlocked on {opened} existing profile(s) that already hold the dossier.");

        try
        {
            new PostRaidPatch().Enable();
            new DossierSpawnPatch().Enable();
            log.Debug(DirectorateLog.RedText("[BLACK DIVISION: DIRECTORATE] Dossier spawn hook armed."));
        }
        catch (System.Exception e)
        {
            log.Error($"Janus raid hooks did not arm. {e.Message}");
        }

        return Task.CompletedTask;
    }

    public static int ApplyAll()
    {
        var opened = 0;
        foreach (var profile in _saves.GetProfiles().Values)
        {
            var pmc = profile?.CharacterData?.PmcData;
            if (pmc == null)
                continue;
            HoldLoyalty(pmc);
            if (Apply(pmc))
                opened++;
        }
        return opened;
    }

    public static void HoldLoyalty(PmcData pmc)
    {
        if (pmc.TradersInfo == null || !pmc.TradersInfo.TryGetValue(ContentLoad.TraderId, out var info) || info == null)
            return;
        var qualifies = (pmc.Info?.Level ?? 0) >= 80 && (info.Standing ?? 0) >= 15 && (info.SalesSum ?? 0) >= 100000;
        if (qualifies)
            return;
        if ((info.LoyaltyLevel ?? 1) > 1)
        {
            info.Standing = 0;
            info.SalesSum = 0;
        }
        info.LoyaltyLevel = 1;
    }

    public static bool Apply(PmcData pmc)
    {
        if (pmc.Info?.Level < 10)
            return false;
        if (pmc.Inventory?.Items == null || pmc.TradersInfo == null)
            return false;
        var dossier = pmc.Inventory.Items.FirstOrDefault(item => item.Template == ContentLoad.DossierId);
        if (dossier == null)
            return false;
        dossier.Upd ??= new Upd();
        dossier.Upd.SpawnedInSession = true;
        if (!pmc.TradersInfo.TryGetValue(ContentLoad.TraderId, out var info) || info == null)
            return false;
        if (info.Unlocked == true)
            return false;
        info.Unlocked = true;
        _log.Info(DirectorateLog.RedText("[BLACK DIVISION: DIRECTORATE] Janus unlocked."));
        return true;
    }

    public sealed class PostRaidPatch : AbstractPatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(LocationLifecycleService).GetMethod("HandlePostRaidPmc", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!;

        [PatchPostfix]
        public static void Postfix()
        {
            try { ApplyAll(); }
            catch (System.Exception e) { _log.Error($"Janus unlock after raid failed: {e.Message}"); }

            try { DriveReplacement.ApplyAll(); }
            catch (System.Exception e) { _log.Error($"Data storage device replacement after raid failed: {e.Message}"); }
        }
    }

    public static bool UnsolicitedContactComplete(MongoId sessionId)
    {
        var pmc = _profiles.GetFullProfile(sessionId)?.CharacterData?.PmcData;
        return pmc?.Quests?.Any(quest => quest.QId == UnsolicitedContact && quest.Status == QuestStatusEnum.Success) == true;
    }

    public sealed class DossierSpawnPatch : AbstractPatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(LocationLootGenerator).GetMethod(nameof(LocationLootGenerator.GenerateDynamicLoot))!;

        [PatchPostfix]
        [HarmonyPriority(Priority.Last)]
        public static void Postfix(string locationName, ref List<SpawnpointTemplate> __result)
        {
            try
            {
                __result = QuestLoot.Apply(__result, locationName, QuestSpawns.All, AnyQuest, message => _log.Debug(DirectorateLog.RedText(message)));
            }
            catch (System.Exception e)
            {
                _log.Error($"Dossier spawn failed: {e.Message}");
            }
        }
    }

    static bool AnyQuest(MongoId questId, QuestStatusEnum status)
    {
        foreach (var profile in _saves.GetProfiles().Values)
        {
            var quests = profile?.CharacterData?.PmcData?.Quests;
            if (quests != null && quests.Any(quest => quest.QId == questId && quest.Status == status))
                return true;
        }
        return false;
    }
}
