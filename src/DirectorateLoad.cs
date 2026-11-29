using System.Threading;
using System.Threading.Tasks;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;

namespace BlackDivision.Directorate;

/// <summary>
/// Confirms the mod loaded. Does not register traders, quests, items, or assort.
/// </summary>
[Injectable(InjectionType.Transient)]
public class DirectorateLoad(ISptLogger<DirectorateLoad> log) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        log.Info("Black Division: Directorate loaded. No trader, quest, or item content is registered.");
        return Task.CompletedTask;
    }
}
