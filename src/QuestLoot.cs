using System;
using System.Collections.Generic;
using System.Linq;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;

namespace BlackDivision.Directorate;

static class QuestLoot
{
    public static List<SpawnpointTemplate> Apply(List<SpawnpointTemplate>? result, string map, IEnumerable<QuestSpawns.Entry> entries, Func<MongoId, QuestStatusEnum, bool> hasQuest, Action<string> placedLog)
    {
        foreach (var entry in entries)
        {
            if (!string.Equals(entry.Map, map, StringComparison.OrdinalIgnoreCase))
                continue;
            var matches = hasQuest(entry.Quest, entry.Status);
            var spawn = entry.When == QuestSpawns.Rule.While ? matches : !matches;
            result = Place(result, entry.Item, spawn, entry.PointId, entry.RootId, entry.Position, entry.Rotation, out var placed);
            if (placed)
                placedLog(entry.Log);
        }
        return result ?? [];
    }

    public static List<SpawnpointTemplate> Place(List<SpawnpointTemplate>? result, MongoId template, bool spawn, string id, string rootId, Vector3 position, Vector3 rotation, out bool placed)
    {
        var kept = new List<SpawnpointTemplate>();
        var found = false;
        foreach (var point in result ?? [])
        {
            if (point.Items != null && point.Items.Any(item => item.Template == template))
            {
                found = true;
                if (spawn)
                    kept.Add(point);
                continue;
            }
            kept.Add(point);
        }
        if (spawn && !found)
            Add(kept, id, rootId, template, position, rotation);
        placed = spawn;
        return kept;
    }

    public static List<SpawnpointTemplate> Without(List<SpawnpointTemplate>? result, params MongoId[] templates)
    {
        result ??= [];
        return result
            .Where(point => point.Items == null || !point.Items.Any(item => templates.Any(template => template == item.Template)))
            .ToList();
    }

    public static void Add(List<SpawnpointTemplate> result, string id, string rootId, MongoId template, Vector3 position, Vector3 rotation)
    {
        var root = new MongoId(rootId);
        result.Add(new SpawnpointTemplate
        {
            Id = id,
            IsContainer = false,
            UseGravity = false,
            RandomRotation = false,
            Position = position,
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
        });
    }
}
