using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Utils;
using WTTServerCommonLib.Services;

namespace BlackDivision.Directorate;

[Injectable(typePriority: OnLoadOrder.Preload)]
public class ContentLoad(
    TradersTable traders,
    ImageRouter images,
    TraderConfig traderConfig,
    JsonUtil json,
    WTTCustomItemServiceExtended items,
    WTTCustomQuestZoneService zones,
    WTTCustomLootspawnService loot,
    WTTCustomQuestService quests,
    WTTCustomHideoutRecipeService recipes,
    WTTCustomAchievementService achievements,
    ISptLogger<ContentLoad> log) : IOnLoad
{
    public static readonly MongoId TraderId = new("674b10c0a1b2c3d4e5f60718");
    public static readonly MongoId DossierId = new("674b10c0a1b2c3d4e5f60701");
    public static readonly MongoId RadioId = new("674b10c0a1b2c3d4e5f60703");
    public static readonly MongoId LedgerId = new("674b10c0a1b2c3d4e5f60704");
    public static readonly MongoId CaseId = new("674b10c0a1b2c3d4e5f60705");
    public static readonly MongoId ReceiptId = new("674b10c0a1b2c3d4e5f60706");
    public static readonly MongoId TransferOrderId = new("674b10c0a1b2c3d4e5f60707");
    public static readonly MongoId FlashDriveId = new("674b10c0a1b2c3d4e5f60708");
    public static readonly MongoId EmptyDriveId = new("674b10c0a1b2c3d4e5f60709");
    public static readonly MongoId RestrictedDriveId = new("674b10c0a1b2c3d4e5f6070a");

    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();
        await items.CreateCustomItems(assembly);
        await zones.CreateCustomQuestZones(assembly);
        await loot.CreateCustomLootSpawns(assembly);
        await quests.CreateCustomQuests(assembly);
        await recipes.CreateHideoutRecipes(assembly);
        await achievements.CreateCustomAchievements(assembly);
        RegisterTrader();
        log.Info(DirectorateLog.RedText("[BLACK DIVISION: DIRECTORATE] Operative Janus, registered. PMC, identified. Knowledge base, updated."));
    }

    void RegisterTrader()
    {
        if (traders.ContainsKey(TraderId))
            return;

        var dir = global::System.IO.Path.Combine(global::System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "db", "trader");
        var tb = json.Deserialize<TraderBase>(global::System.IO.File.ReadAllText(global::System.IO.Path.Combine(dir, "base.json")));
        if (tb == null)
        {
            log.Error("Janus base.json did not load.");
            return;
        }

        traders[TraderId] = new Trader
        {
            Base = tb,
            Assort = new TraderAssort
            {
                Items = [],
                BarterScheme = new(),
                LoyalLevelItems = new(),
                NextResupply = tb.NextResupply
            },
            QuestAssort = new()
            {
                ["started"] = new(),
                ["success"] = new(),
                ["fail"] = new()
            },
            Dialogue = new()
        };

        if (!traderConfig.UpdateTime.Any(u => u.TraderId == TraderId))
            traderConfig.UpdateTime.Add(new UpdateTime { Name = "Janus", TraderId = TraderId, Seconds = new MinMax<int>(3600, 3600) });

        var avatar = global::System.IO.Path.Combine(dir, "avatar.png");
        if (global::System.IO.File.Exists(avatar))
            images.AddRoute("/files/trader/avatar/janus", avatar);
    }
}
