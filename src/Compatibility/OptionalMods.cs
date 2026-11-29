namespace BlackDivision.Directorate.Compatibility;

/// <summary>
/// Placeholders for optional mods. These types are not registered with the server
/// and do not reference VisitAPI, ISB, Lotus, WTT, or Black Division assemblies.
/// Detection is unimplemented on purpose: ids are still Research Required.
/// </summary>
public static class OptionalMods
{
    public static bool StoryPackPresent => false;

    public static bool BlackDivisionBotsPresent => false;

    public static bool AishiPresent => false;

    public static bool IsbSpecialForcesPresent => false;

    public static bool LotusPresent => false;
}
