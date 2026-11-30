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
                if (!string.Equals(locationName, "laboratory", System.StringComparison.OrdinalIgnoreCase))
                    return;
                __result ??= [];
                var dossier = false;
                var radio = false;
                foreach (var profile in _saves.GetProfiles().Values)
                {
                    var quests = profile?.CharacterData?.PmcData?.Quests;
                    if (quests == null)
                        continue;
                    if (quests.Any(quest => quest.QId == UnsolicitedContact && quest.Status == QuestStatusEnum.Success))
                        dossier = true;
                    if (quests.Any(quest => quest.QId == SecureLine && quest.Status == QuestStatusEnum.Started))
                        radio = true;
                }
                __result = __result
                    .Where(point => point.Items == null || !point.Items.Any(item =>
                        item.Template == ContentLoad.DossierId || item.Template == ContentLoad.RadioId))
                    .ToList();
                if (!dossier)
                {
                    __result.Add(DeskPoint("bd-directorate-dossier", "674b10c0a1b2c3d4e5f60731", ContentLoad.DossierId, new Vector3(0, 0, 0)));
                    _log.Debug(DirectorateLog.RedText("[BLACK DIVISION: DIRECTORATE] Dossier placed on the Laboratory desk."));
                }
                if (radio)
                {
                    __result.Add(DeskPoint("bd-directorate-radio", "674b10c0a1b2c3d4e5f60732", ContentLoad.RadioId, new Vector3(-90, 0, 0)));
                    _log.Debug(DirectorateLog.RedText("[BLACK DIVISION: DIRECTORATE] Radio placed on the Laboratory desk."));
                }
            }
            catch (System.Exception e)
            {
                _log.Error($"Dossier spawn failed: {e.Message}");
            }
        }
    }

    static SpawnpointTemplate DeskPoint(string id, string rootId, MongoId template, Vector3 rotation)
    {
        var root = new MongoId(rootId);
        return new SpawnpointTemplate
        {
            Id = id,
            IsContainer = false,
            UseGravity = false,
            RandomRotation = false,
            Position = new Vector3(-266.907f, 4.938f, -374.339f),
            Rotation = rotation,
            IsAlwaysSpawn = true,
            IsGroupPosition = false,
            Root = root,
            Items =
            [
                new SptLootItem
                {
                    Id = root,
                    Template = template,
                    Upd = new Upd { StackObjectsCount = 1, SpawnedInSession = true }
                }
            ]
        };
    }
}
