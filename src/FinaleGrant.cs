using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Commerce;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Servers;

namespace BlackDivision.Directorate;

/// <summary>
/// An act finale grants one achievement, from the turn-in reward of the path that was completed.
/// The other path's achievement is not granted. A profile that finished the quest before the
/// achievement existed receives it the next time the server loads.
/// The next act adds one entry here, beside the achievement record and the quest reward.
/// </summary>
[Injectable(typePriority: OnLoadOrder.PostLoad)]
public class FinaleGrant(SaveServer saves, RewardHelper rewards, ISptLogger<FinaleGrant> log) : IOnLoad
{
    static readonly (MongoId Quest, MongoId Achievement)[] Finales =
    [
        (new MongoId("674b10c0a1b2c3d4e5f60738"), new MongoId("674b10c0a1b2c3d4e5f60742")),
        (new MongoId("674b10c0a1b2c3d4e5f6073a"), new MongoId("674b10c0a1b2c3d4e5f60744"))
    ];

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var granted = 0;
        foreach (var profile in saves.GetProfiles().Values)
        {
            var pmc = profile?.CharacterData?.PmcData;
            if (pmc?.Quests == null || profile == null)
                continue;

            pmc.Achievements ??= new Dictionary<MongoId, long>();
            foreach (var (quest, achievement) in Finales)
            {
                if (pmc.Achievements.ContainsKey(achievement))
                    continue;
                var finished = false;
                foreach (var entry in pmc.Quests)
                {
                    if (entry.QId == quest && entry.Status == QuestStatusEnum.Success)
                    {
                        finished = true;
                        break;
                    }
                }
                if (!finished)
                    continue;

                rewards.AddAchievementToProfile(profile, achievement);
                granted++;
            }
        }

        if (granted > 0)
            log.Info($"Granted {granted} finale achievement(s) already earned.");
        return Task.CompletedTask;
    }
}
