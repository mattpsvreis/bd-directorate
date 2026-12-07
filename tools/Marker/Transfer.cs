using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI;
using HarmonyLib;
using JsonType;
using Newtonsoft.Json;
using SPT.Common.Http;
using UnityEngine;

namespace BlackDivision.Directorate.Marker;

public class TransferEntry
{
    public string Id;
    public string Location;
    public string VisitZoneId;
    public string ZoneId;
    public string Label;
    public float Duration;
    public string InputItem;
    public string OutputItem;
    public string QuestId;
    public string ConditionId;
    public bool ToQuestInventory = true;
    public TransferPoint Position;
    public TransferPoint Rotation;
    public TransferPoint Scale;
}

public class TransferPoint
{
    public float X;
    public float Y;
    public float Z;
    public float W;
}

public class TransferTrigger : TriggerWithId
{
    public TransferEntry Entry;
    public bool Busy;
    public bool Done;

    public void Configure(TransferEntry entry)
    {
        Entry = entry;
    }
}

static class TransferZones
{
    [HarmonyPatch(typeof(GameWorld), "OnGameStarted")]
    static class OnRaid
    {
        static void Postfix(GameWorld __instance)
        {
            try { Spawn(__instance); }
            catch (Exception e) { Plugin.Log.LogError("Transfers did not spawn. " + e); }
        }
    }

    static void Spawn(GameWorld world)
    {
        var json = RequestHandler.GetJson("/bd-directorate/interactions");
        if (string.IsNullOrWhiteSpace(json) || json == "null" || json == "[]")
        {
            Plugin.Log.LogInfo("No transfer interactions. Response: " + json);
            return;
        }
        if (!json.TrimStart().StartsWith("["))
        {
            Plugin.Log.LogError("Transfer list was not an array. " + json);
            return;
        }

        var entries = JsonConvert.DeserializeObject<List<TransferEntry>>(json);
        if (entries == null)
            return;

        var map = world.LocationId ?? "";
        var placed = 0;
        foreach (var entry in entries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Location))
            {
                Plugin.Log.LogInfo("Transfer '" + (entry == null ? "" : entry.Id) + "' has no map yet.");
                continue;
            }
            if (!SameMap(entry.Location, map))
            {
                Plugin.Log.LogInfo("Transfer '" + entry.Id + "' is for " + entry.Location + ". This raid is " + map + ".");
                continue;
            }
            if (!string.IsNullOrWhiteSpace(entry.VisitZoneId))
            {
                Place(entry, entry.VisitZoneId, false);
                placed++;
            }
            if (!string.IsNullOrWhiteSpace(entry.ZoneId))
            {
                Place(entry, entry.ZoneId, true);
                placed++;
            }
        }
        Plugin.Log.LogInfo("Placed " + placed + " transfer zone(s) on " + map + ".");
    }

    static bool SameMap(string configured, string raid)
    {
        if (string.Equals(configured, raid, StringComparison.OrdinalIgnoreCase))
            return true;
        return GroundZero(configured) && GroundZero(raid);
    }

    static bool GroundZero(string id)
    {
        return string.Equals(id, "Sandbox", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "Sandbox_high", StringComparison.OrdinalIgnoreCase);
    }

    static void Place(TransferEntry entry, string zoneId, bool transfer)
    {
        var box = new GameObject(zoneId);
        var collider = box.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        box.transform.position = Point(entry.Position);
        box.transform.localScale = Point(entry.Scale, 2f, 3f, 2f);
        var rotation = entry.Rotation;
        box.transform.rotation = rotation == null
            ? Quaternion.identity
            : new Quaternion(rotation.X, rotation.Y, rotation.Z, rotation.W == 0f ? 1f : rotation.W);
        if (transfer)
        {
            var trigger = box.AddComponent<TransferTrigger>();
            trigger.Configure(entry);
            trigger.SetId(zoneId);
        }
        else
        {
            var visit = box.AddComponent<TriggerWithId>();
            visit.SetId(zoneId);
        }
        box.layer = LayerMask.NameToLayer("Triggers");
    }

    static Vector3 Point(TransferPoint point, float x = 0f, float y = 0f, float z = 0f)
    {
        if (point == null)
            return new Vector3(x, y, z);
        return new Vector3(point.X, point.Y, point.Z);
    }
}

static class TransferTracker
{
    static readonly Dictionary<int, TransferTrigger> _inside = new Dictionary<int, TransferTrigger>();

    public static void Set(Player player, TransferTrigger trigger)
    {
        if (player != null && trigger != null)
            _inside[player.GetInstanceID()] = trigger;
    }

    public static void Clear(Player player, TransferTrigger trigger)
    {
        if (player == null)
            return;
        var id = player.GetInstanceID();
        if (_inside.TryGetValue(id, out var current) && (trigger == null || current == trigger))
            _inside.Remove(id);
    }

    public static TransferTrigger Get(Player player)
    {
        if (player == null)
            return null;
        _inside.TryGetValue(player.GetInstanceID(), out var trigger);
        return trigger;
    }
}

[HarmonyPatch(typeof(Player), "AddTriggerZone")]
static class EnterZone
{
    static void Postfix(Player __instance, TriggerWithId zone)
    {
        if (zone is TransferTrigger trigger)
        {
            TransferTracker.Set(__instance, trigger);
            __instance.SearchForInteractions();
        }
    }
}

[HarmonyPatch(typeof(Player), "RemoveTriggerZone")]
static class LeaveZone
{
    static void Postfix(Player __instance, TriggerWithId zone)
    {
        if (zone is TransferTrigger trigger)
        {
            TransferTracker.Clear(__instance, trigger);
            __instance.SearchForInteractions();
        }
    }
}

[HarmonyPatch(typeof(GamePlayerOwner), "InteractionsChangedHandler")]
static class ShowTransfer
{
    [HarmonyPriority(Priority.First)]
    static bool Prefix(GamePlayerOwner __instance)
    {
        var player = __instance.Player;
        var trigger = TransferTracker.Get(player);
        if (trigger == null || trigger.Done || !Ready(player, trigger.Entry))
            return true;

        var state = new AvailableInteractionState();
        state.Actions.Add(new InteractionAction
        {
            Name = string.IsNullOrWhiteSpace(trigger.Entry.Label) ? "Transfer data" : trigger.Entry.Label,
            Action = () => Begin(__instance, trigger)
        });
        state.InitSelected();
        __instance.AvailableInteractionState.Value = state;
        return false;
    }

    static bool Ready(Player player, TransferEntry entry)
    {
        if (player == null || entry == null || string.IsNullOrWhiteSpace(entry.InputItem) || string.IsNullOrWhiteSpace(entry.OutputItem))
            return false;
        if (string.IsNullOrWhiteSpace(entry.QuestId) || !QuestStarted(player, entry.QuestId))
            return false;
        return Find(player, entry.InputItem) != null && Find(player, entry.OutputItem) == null;
    }

    static void Begin(GamePlayerOwner owner, TransferTrigger trigger)
    {
        var player = owner.Player;
        var entry = trigger.Entry;
        if (trigger.Busy || trigger.Done || !Ready(player, entry))
            return;
        if (!(player.CurrentState is IdlePlayerState))
        {
            NotificationManager.DisplaySingletonWarningNotification("You cannot do this while moving.", ENotificationDurationType.Default);
            return;
        }

        var input = Find(player, entry.InputItem);
        trigger.Busy = true;
        var caption = string.IsNullOrWhiteSpace(entry.Label) ? "Transfer data" : entry.Label;
        if (caption.IndexOf("{0", StringComparison.Ordinal) < 0)
            caption += " {0:0}";
        owner.ShowObjectivesPanel(caption, entry.Duration);
        player.CurrentManagedState.Plant(true, false, entry.Duration, success =>
        {
            owner.CloseObjectivesPanel();
            owner.ClearInteractionState();
            if (!success)
            {
                trigger.Busy = false;
                return;
            }
            player.StartCoroutine(FinishNextFrame(player, trigger, input));
        });
    }

    static IEnumerator FinishNextFrame(Player player, TransferTrigger trigger, Item input)
    {
        yield return null;
        Finish(player, trigger, input);
    }

    static async void Finish(Player player, TransferTrigger trigger, Item input)
    {
        try
        {
            var entry = trigger.Entry;
            var current = Find(player, entry.InputItem);
            if (current == null || input == null || current.Id != input.Id)
            {
                Plugin.Log.LogWarning("Transfer stopped. The required item was no longer there.");
                return;
            }
            if (Find(player, entry.OutputItem) != null)
                return;

            var inventory = player.InventoryController;
            var removed = ItemManipulator.Remove(current, inventory, true);
            if (removed.Failed)
            {
                Plugin.Log.LogError("Transfer could not take the required item. " + removed.Error);
                return;
            }

            var taken = await inventory.TryRunNetworkTransaction(removed);
            if (taken == null || !taken.Succeed)
            {
                Plugin.Log.LogError("Transfer could not take the required item.");
                return;
            }
            if (!await Give(player, entry))
                return;

            trigger.Done = true;
            Mark(player, entry);
            player.SearchForInteractions();
        }
        catch (Exception e)
        {
            Plugin.Log.LogError("Transfer failed. " + e);
        }
        finally
        {
            trigger.Busy = false;
        }
    }

    static async Task<bool> Give(Player player, TransferEntry entry)
    {
        var inventory = player.InventoryController;
        var factory = Singleton<ItemFactory>.Instance;
        var stash = factory.CreateFakeStash(null);
        var grid = new Grid("transfer", 5, 5, false, Array.Empty<ItemFilter>(), stash);
        stash.Grids[0] = grid;
        ((Item)stash).CurrentAddress = inventory.CreateItemAddress();
        var id = new MongoID(inventory.NextId);
        var flat = new FlatItem
        {
            _id = id,
            _tpl = new MongoID(entry.OutputItem),
            parentId = new MongoID(((Item)stash).Id),
            slotId = grid.ID,
            location = null,
            upd = null
        };
        factory.FlatItemsToTree(new[] { flat }, false, new Dictionary<string, Item> { { ((Item)stash).Id, stash } });
        var created = grid.Items.ToArray();
        if (created.Length == 0)
        {
            Plugin.Log.LogError("Transfer did not create the resulting item.");
            return false;
        }

        foreach (var item in created)
        {
            item.SpawnedInSession = true;
            IEnumerable<CompoundItem> targets = entry.ToQuestInventory
                ? new Stash[] { inventory.Inventory.QuestRaidItems }.Where(stashItem => stashItem != null)
                : new[] { inventory.Inventory.Equipment };
            var placed = ItemManipulator.QuickFindAppropriatePlace(item, inventory, targets, ItemManipulator.EMoveItemOrder.PickUp, true);
            if (placed.Failed)
            {
                Plugin.Log.LogError("Transfer could not place the resulting item. " + placed.Error);
                return false;
            }
            var move = await inventory.TryRunNetworkTransaction(placed);
            if (move == null || !move.Succeed)
            {
                Plugin.Log.LogError("Transfer could not place the resulting item.");
                return false;
            }
        }
        return true;
    }

    static Item Find(Player player, string template)
    {
        MongoID id;
        try { id = new MongoID(template); }
        catch { return null; }
        return player.Inventory.GetPlayerItems(EPlayerItems.InRaidItems).FirstOrDefault(item => item.TemplateId == id);
    }

    static bool QuestStarted(Player player, string questId)
    {
        var book = player.QuestController == null ? null : player.QuestController.Quests;
        if (book == null)
            return false;
        foreach (Quest quest in book)
        {
            if (quest != null && quest.QuestStatus == EQuestStatus.Started && string.Equals(quest.Id, questId, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    static void Mark(Player player, TransferEntry entry)
    {
        var book = player.QuestController == null ? null : player.QuestController.Quests;
        if (book == null)
            return;
        foreach (Quest quest in book)
        {
            if (quest == null || quest.QuestStatus != EQuestStatus.Started || quest.Conditions == null)
                continue;
            if (!string.Equals(quest.Id, entry.QuestId, StringComparison.OrdinalIgnoreCase))
                continue;
            if (!quest.Conditions.TryGetValue(EQuestStatus.AvailableForFinish, out var conditions) || conditions == null)
                continue;
            foreach (Condition condition in conditions)
            {
                var zone = condition as ConditionZone;
                var matchesId = !string.IsNullOrWhiteSpace(entry.ConditionId) && string.Equals(condition.id, entry.ConditionId, StringComparison.OrdinalIgnoreCase);
                var matchesZone = zone != null && condition.GetType().Name == "ConditionSalvage" && zone.zoneId == entry.ZoneId;
                if (!matchesId && !matchesZone)
                    continue;
                player.QuestController.OnConditionValueChanged(quest, EQuestStatus.Started, condition, true);
                return;
            }
        }
    }
}
