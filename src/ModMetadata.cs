using System.Collections.Generic;
using SemanticVersioning;
using SPTarkov.Server.Core.Models.Spt.Mod;

namespace BlackDivision.Directorate;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.dark.bd.directorate";
    public string Name { get; init; } = "Black Division: Directorate";
    public string Author { get; init; } = "unpublished";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new("0.13.0");
    public Range SptVersion { get; init; } = new("~4.1.0");
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; } = new()
    {
        ["com.wtt.commonlib"] = new("~3.0.8"),
        ["com.wtt.contentbackport"] = new("~2.0.7")
    };
    public string? Url { get; init; }
    public string License { get; init; } = "All Rights Reserved";
}
