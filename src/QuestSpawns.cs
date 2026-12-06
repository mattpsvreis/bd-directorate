using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Enums;

namespace BlackDivision.Directorate;

static class QuestSpawns
{
    public enum Rule
    {
        While,
        Until
    }

    public sealed record Entry(
        string Map,
        MongoId Item,
        MongoId Quest,
        QuestStatusEnum Status,
        Rule When,
        string PointId,
        string RootId,
        Vector3 Position,
        Vector3 Rotation,
        string Log);

    static readonly Vector3 LabDesk = new(-266.907f, 4.938f, -374.339f);

    public static readonly Entry[] All =
    [
        new("laboratory", ContentLoad.DossierId, ContactGate.UnsolicitedContact, QuestStatusEnum.Success, Rule.Until,
            "bd-directorate-dossier", "674b10c0a1b2c3d4e5f60731", LabDesk, new Vector3(0, 0, 0),
            "[BLACK DIVISION: DIRECTORATE] Dossier placed on the Laboratory desk."),
        new("laboratory", ContentLoad.RadioId, ContactGate.SecureLine, QuestStatusEnum.Started, Rule.While,
            "bd-directorate-radio", "674b10c0a1b2c3d4e5f60732", LabDesk, new Vector3(-90, 0, 0),
            "[BLACK DIVISION: DIRECTORATE] Radio placed on the Laboratory desk."),
        new("rezervbase", ContentLoad.LedgerId, ContactGate.MissingInventory, QuestStatusEnum.Started, Rule.While,
            "bd-directorate-ledger", "674b10c0a1b2c3d4e5f60733", new Vector3(-163.974f, 0.422f, 34.387f), new Vector3(0, 0, 0),
            "[BLACK DIVISION: DIRECTORATE] Ledger placed on the Reserve desk."),
        new("interchange", ContentLoad.CaseId, ContactGate.ProfessionalCourtesy, QuestStatusEnum.Started, Rule.While,
            "bd-directorate-equipment-cache", "674b10c0a1b2c3d4e5f60734", new Vector3(-80.836f, 22.043f, 66.781f), new Vector3(0, 54, 0),
            "[BLACK DIVISION: DIRECTORATE] Equipment case placed in the Interchange trunk."),
        new("tarkovstreets", ContentLoad.ReceiptId, ContactGate.LooseEnds, QuestStatusEnum.Started, Rule.While,
            "bd-directorate-receipt", "674b10c0a1b2c3d4e5f60735", new Vector3(280.963f, 8.327f, 388.793f), new Vector3(0, 0, 0),
            "[BLACK DIVISION: DIRECTORATE] Receipt placed in Concordia Apartment 64."),
        new("interchange", ContentLoad.TransferOrderId, ContactGate.InformationAsymmetry, QuestStatusEnum.Started, Rule.While,
            "bd-directorate-transfer-order", "674b10c0a1b2c3d4e5f60736", new Vector3(-63.806f, 27.973f, -161.339f), new Vector3(0, 0, 0),
            "[BLACK DIVISION: DIRECTORATE] Transfer order placed in the Interchange office."),
        new("lighthouse", ContentLoad.FlashDriveId, ContactGate.RadioSilence, QuestStatusEnum.Started, Rule.While,
            "bd-directorate-flash-drive", "674b10c0a1b2c3d4e5f60737", new Vector3(-116.513f, 40.761f, 89.636f), new Vector3(0, 0, 0),
            "[BLACK DIVISION: DIRECTORATE] Flash drive placed at the Lighthouse chalet.")
    ];
}
