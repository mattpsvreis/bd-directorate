using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services.Commerce;
using SPTarkov.Server.Core.Utils;

namespace BlackDivision.Directorate;

/// <summary>
/// Raid transfers. Each entry names a map, a zone, a label, a duration, an input item, and an output item.
/// The client plugin reads them from /bd-directorate/interactions.
/// </summary>
public sealed class TransferEntry
{
    public string Id { get; set; } = "";
    public string Location { get; set; } = "";
    public string VisitZoneId { get; set; } = "";
    public string ZoneId { get; set; } = "";
    public string Label { get; set; } = "";
    public float Duration { get; set; }
    public string InputItem { get; set; } = "";
    public string OutputItem { get; set; } = "";
    public string QuestId { get; set; } = "";
    public string ConditionId { get; set; } = "";
    public bool ToQuestInventory { get; set; } = true;
    public TransferPoint Position { get; set; } = new();
    public TransferPoint Rotation { get; set; } = new();
    public TransferPoint Scale { get; set; } = new();
}

public sealed class TransferPoint
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    public float W { get; set; }
}

[Injectable(InjectionType.Singleton, typePriority: OnLoadOrder.PostLoad)]
public class TransferCatalog(JsonUtil json, ISptLogger<TransferCatalog> log) : IOnLoad
{
    public IReadOnlyList<TransferEntry> Entries { get; private set; } = [];

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var dir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "db", "interactions");
        if (!Directory.Exists(dir))
        {
            log.Warning("No interaction directory. Transfers will not be offered.");
            return Task.CompletedTask;
        }

        var loaded = new List<TransferEntry>();
        foreach (var file in Directory.EnumerateFiles(dir, "*.json"))
        {
            var entries = json.Deserialize<List<TransferEntry>>(File.ReadAllText(file));
            if (entries == null)
            {
                log.Error($"Interactions in {System.IO.Path.GetFileName(file)} did not load.");
                continue;
            }
            loaded.AddRange(entries);
        }

        Entries = loaded;
        log.Info($"Loaded {loaded.Count} transfer interaction(s).");
        return Task.CompletedTask;
    }
}

[Injectable]
public class InteractionRouter : StaticRouter
{
    public InteractionRouter(JsonUtil json, TransferCatalog catalog)
        : base(json,
        [
            new RouteAction("/bd-directorate/interactions", (url, info, sessionId, output, cancellationToken) =>
                ValueTask.FromResult<object>(json.Serialize(catalog.Entries.ToList()) ?? "[]"))
        ])
    {
    }
}

/// <summary>
/// A lost empty drive is replaced once, and only while Beyond Obligation is still accepted
/// and the profile has neither drive. The transfer line follows the filled drive:
/// losing it clears the objective, extracting with it restores the objective.
/// </summary>
[Injectable(typePriority: OnLoadOrder.PostLoad)]
public class DriveReplacement(SaveServer saves, MailSendService mail, ISptLogger<DriveReplacement> log) : IOnLoad
{
    public const string BeyondObligationId = "674b10c0a1b2c3d4e5f60738";
    public const string TransferConditionId = "674b10c0a1b2c3d4e5f60955";
    public static readonly MongoId EmptyDriveId = new("674b10c0a1b2c3d4e5f60709");
    public static readonly MongoId FilledDriveId = new("674b10c0a1b2c3d4e5f6070a");

    static SaveServer _saves = null!;
    static MailSendService _mail = null!;
    static ISptLogger<DriveReplacement> _log = null!;

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        _saves = saves;
        _mail = mail;
        _log = log;
        ApplyAll();
        return Task.CompletedTask;
    }

    public static void ApplyAll()
    {
        if (_saves == null)
            return;

        foreach (var pair in _saves.GetProfiles())
            Apply(pair.Key, pair.Value);
    }

    static void Apply(MongoId sessionId, SptProfile? profile)
    {
        var pmc = profile?.CharacterData?.PmcData;
        if (pmc?.Quests == null || pmc.Inventory?.Items == null || profile == null)
            return;

        var quest = pmc.Quests.FirstOrDefault(item => item.QId == BeyondObligationId && item.Status == QuestStatusEnum.Started);
        if (quest == null)
            return;

        var hasFilled = Holds(pmc, profile, FilledDriveId);
        quest.CompletedConditions ??= [];
        var listed = quest.CompletedConditions.Contains(TransferConditionId);
        if (hasFilled && !listed)
            quest.CompletedConditions.Add(TransferConditionId);
        if (!hasFilled && listed)
            quest.CompletedConditions.Remove(TransferConditionId);

        if (Holds(pmc, profile, EmptyDriveId) || hasFilled)
            return;

        var item = new Item
        {
            Id = new MongoId(),
            Template = EmptyDriveId,
            Upd = new Upd { StackObjectsCount = 1, SpawnedInSession = false }
        };
        _mail.SendDirectNpcMessageToPlayer(
            sessionId,
            ContentLoad.TraderId,
            MessageType.MessageWithItems,
            "The storage device I provided is no longer in your possession.\n\nI'm sending a replacement. I would prefer this one reached the terminal.",
            [item],
            31536000);
        _log.Info("Janus replaced a lost data storage device.");
    }

    static bool Holds(PmcData pmc, SptProfile profile, MongoId template)
    {
        if (pmc.Inventory?.Items?.Any(item => item.Template == template) == true)
            return true;
        if (profile.DialogueRecords == null)
            return false;

        foreach (var dialogue in profile.DialogueRecords.Values)
        {
            if (dialogue.Messages == null)
                continue;
            foreach (var message in dialogue.Messages)
            {
                if (message.RewardCollected == true || message.Items?.Data == null)
                    continue;
                if (message.Items.Data.Any(item => item.Template == template))
                    return true;
            }
        }
        return false;
    }
}
