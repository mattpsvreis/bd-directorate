using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace BlackDivision.Directorate.Marker;

[BepInPlugin("com.bd.directorate.marker", "Directorate Marker", "0.5.2")]
[BepInDependency("com.wtt.commonlib")]
public class Plugin : BaseUnityPlugin
{
    public static ManualLogSource Log;

    ConfigEntry<string> _id;
    ConfigEntry<string> _kind;
    ConfigEntry<string> _location;
    ConfigEntry<int> _selected;
    ConfigEntry<float> _px, _py, _pz;
    ConfigEntry<float> _rx, _ry, _rz;
    ConfigEntry<float> _sx, _sy, _sz;
    ConfigEntry<bool> _newAtCrosshair;
    ConfigEntry<bool> _delete;
    ConfigEntry<bool> _export;
    ConfigEntry<KeyboardShortcut> _place;

    readonly List<Box> _boxes = new List<Box>();
    bool _silence;
    string _captureFile;
    string _captureCopy;

    void Awake()
    {
        Log = Logger;
        new Harmony("com.bd.directorate.marker").PatchAll(typeof(Plugin).Assembly);
        var kinds = new AcceptableValueList<string>("placeitem", "visit", "botzonekill", "flarezone", "loot");
        var maps = new AcceptableValueList<string>(
            "laboratory",
            "bigmap",
            "factory4_day",
            "factory4_night",
            "Interchange",
            "Labyrinth",
            "Lighthouse",
            "Private Area",
            "RezervBase",
            "Sandbox",
            "Sandbox_high",
            "Shoreline",
            "Suburbs",
            "TarkovStreets",
            "Terminal",
            "Town",
            "Woods");
        _id = Bind("Box", "Id", "bd_marker", "Name written into the export.");
        _kind = Bind("Box", "Kind", "placeitem", "placeitem and visit are quest zones. loot is a loose-item point.", kinds);
        _location = Bind("Box", "Location", "laboratory", "Raid map id written into the export. Sandbox and Sandbox_high are Ground Zero. Sandbox_high is the one above level 20.", maps);
        _selected = Bind("Box", "Selected", 0, "Which box the numbers below edit. First box is 0.");
        _place = Config.Bind("Actions", "Place", new KeyboardShortcut(KeyCode.F9),
            "Create a box on the surface you are looking at. Works while F12 is closed.");
        _px = Step("Transform", "Position X", 0f, "Meters.");
        _py = Step("Transform", "Position Y", 0f, "Meters.");
        _pz = Step("Transform", "Position Z", 0f, "Meters.");
        _rx = Step("Transform", "Rotation X", 0f, "Degrees.");
        _ry = Step("Transform", "Rotation Y", 0f, "Degrees.");
        _rz = Step("Transform", "Rotation Z", 0f, "Degrees.");
        _sx = Step("Transform", "Scale X", 0.25f, "Meters.");
        _sy = Step("Transform", "Scale Y", 0.25f, "Meters.");
        _sz = Step("Transform", "Scale Z", 0.25f, "Meters.");

        _newAtCrosshair = Button("Actions", "New at crosshair", NewAtCrosshair);
        _delete = Button("Actions", "Delete selected", DeleteSelected);
        _export = Button("Actions", "Export", Export);

        Hook(_id);
        Hook(_kind);
        Hook(_location);
        Hook(_px);
        Hook(_py);
        Hook(_pz);
        Hook(_rx);
        Hook(_ry);
        Hook(_rz);
        Hook(_sx);
        Hook(_sy);
        Hook(_sz);
        _selected.SettingChanged += (_, __) => { if (!_silence) Show(Index()); };

        var markerFolder = Path.Combine(BepInEx.Paths.PluginPath, "DirectorateMarker");
        Directory.CreateDirectory(markerFolder);
        _captureFile = Path.Combine(markerFolder, "capture.json");
        var pluginFolder = Path.GetDirectoryName(Info.Location);
        Directory.CreateDirectory(pluginFolder);
        _captureCopy = Path.Combine(pluginFolder, "capture.json");
        Logger.LogInfo("Directorate ready. F9 places a box. Export writes " + _captureFile);
    }

    void Update()
    {
        if (_place.Value.IsDown())
            NewAtCrosshair();
    }

    void Hook<T>(ConfigEntry<T> entry)
    {
        entry.SettingChanged += (_, __) => { if (!_silence) Pull(); };
    }

    void NewAtCrosshair()
    {
        var cam = Camera.main;
        if (cam == null)
        {
            Logger.LogWarning("No camera.");
            return;
        }

        var ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out var hit, 12f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Logger.LogWarning("No solid surface within 12 meters. Close F12, aim, open F12, then press the button.");
            return;
        }

        var scale = ReadScale();
        var box = new Box
        {
            Id = string.IsNullOrWhiteSpace(_id.Value) ? "bd_marker_" + (_boxes.Count + 1) : _id.Value.Trim(),
            Kind = _kind.Value,
            Location = _location.Value,
            Position = hit.point + (hit.normal * (scale.y * 0.5f)),
            Euler = Vector3.zero,
            Scale = scale
        };
        Spawn(box);
        _boxes.Add(box);
        Show(_boxes.Count - 1);
        Logger.LogInfo("Created " + box.Id + " " + box.Kind + " at " + Format(box.Position));
    }

    void DeleteSelected()
    {
        var index = Index();
        if (index < 0)
            return;
        Destroy(_boxes[index].Object);
        _boxes.RemoveAt(index);
        if (_boxes.Count == 0)
            return;
        Show(Math.Min(index, _boxes.Count - 1));
    }

    void Pull()
    {
        if (_boxes.Count == 0)
            return;
        var box = _boxes[Index()];
        box.Id = _id.Value ?? "";
        box.Kind = _kind.Value;
        box.Location = _location.Value;
        box.Position = new Vector3(_px.Value, _py.Value, _pz.Value);
        box.Euler = new Vector3(_rx.Value, _ry.Value, _rz.Value);
        box.Scale = ReadScale();
        Apply(box);
        Paint();
    }

    void Show(int index)
    {
        if (index < 0 || index >= _boxes.Count)
            return;
        var box = _boxes[index];
        _silence = true;
        Set(_selected, index);
        Set(_id, box.Id);
        Set(_kind, box.Kind);
        Set(_location, box.Location);
        Set(_px, box.Position.x);
        Set(_py, box.Position.y);
        Set(_pz, box.Position.z);
        Set(_rx, box.Euler.x);
        Set(_ry, box.Euler.y);
        Set(_rz, box.Euler.z);
        Set(_sx, box.Scale.x);
        Set(_sy, box.Scale.y);
        Set(_sz, box.Scale.z);
        _silence = false;
        Paint();
    }

    void Export()
    {
        try
        {
            if (_boxes.Count == 0)
            {
                Logger.LogWarning("No boxes to export.");
                return;
            }

            var text = ZoneText(_boxes);
            File.WriteAllText(_captureFile, text);
            File.WriteAllText(_captureCopy, text);
            Logger.LogInfo("Wrote " + _boxes.Count + " zones to " + _captureFile);
        }
        catch (Exception e)
        {
            Logger.LogError("Export failed. " + e);
        }
    }

    static string ZoneText(List<Box> boxes)
    {
        var text = new StringBuilder();
        text.AppendLine("[");
        for (var i = 0; i < boxes.Count; i++)
        {
            var box = boxes[i];
            var rotation = Quaternion.Euler(box.Euler);
            text.AppendLine("  {");
            Line(text, "ZoneId", box.Id, true);
            Line(text, "ZoneName", box.Id, true);
            Line(text, "ZoneLocation", box.Location, true);
            Line(text, "ZoneType", box.Kind, true);
            Line(text, "FlareType", "", true);
            text.AppendLine("    \"Position\": { \"X\": \"" + Num(box.Position.x) + "\", \"Y\": \"" + Num(box.Position.y) + "\", \"Z\": \"" + Num(box.Position.z) + "\" },");
            text.AppendLine("    \"Rotation\": { \"X\": \"" + Num(rotation.x) + "\", \"Y\": \"" + Num(rotation.y) + "\", \"Z\": \"" + Num(rotation.z) + "\", \"W\": \"" + Num(rotation.w) + "\" },");
            text.AppendLine("    \"Euler\": { \"X\": \"" + Num(box.Euler.x) + "\", \"Y\": \"" + Num(box.Euler.y) + "\", \"Z\": \"" + Num(box.Euler.z) + "\" },");
            text.AppendLine("    \"Scale\": { \"X\": \"" + Num(box.Scale.x) + "\", \"Y\": \"" + Num(box.Scale.y) + "\", \"Z\": \"" + Num(box.Scale.z) + "\" }");
            text.Append("  }");
            text.AppendLine(i == boxes.Count - 1 ? "" : ",");
        }
        text.AppendLine("]");
        return text.ToString();
    }

    void Spawn(Box box)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "DirectorateMarker";
        var collider = cube.GetComponent<Collider>();
        if (collider != null)
            collider.isTrigger = true;
        var renderer = cube.GetComponent<Renderer>();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.material = MakeMaterial();
        box.Object = cube;
        Apply(box);
    }

    void Apply(Box box)
    {
        if (box.Object == null)
            return;
        box.Object.transform.position = box.Position;
        box.Object.transform.rotation = Quaternion.Euler(box.Euler);
        box.Object.transform.localScale = box.Scale;
    }

    void Paint()
    {
        for (var i = 0; i < _boxes.Count; i++)
        {
            var renderer = _boxes[i].Object != null ? _boxes[i].Object.GetComponent<Renderer>() : null;
            if (renderer != null)
                renderer.material.color = i == Index()
                    ? new Color(0.2f, 1f, 0.3f, 0.45f)
                    : new Color(1f, 0.15f, 0.1f, 0.35f);
        }
    }

    int Index()
    {
        if (_boxes.Count == 0)
            return -1;
        return Mathf.Clamp(_selected.Value, 0, _boxes.Count - 1);
    }

    Vector3 ReadScale()
    {
        return new Vector3(
            Mathf.Max(0.05f, _sx.Value),
            Mathf.Max(0.05f, _sy.Value),
            Mathf.Max(0.05f, _sz.Value));
    }

    static Material MakeMaterial()
    {
        var shader = Shader.Find("Standard") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Hidden/Internal-Colored");
        var material = new Material(shader);
        material.color = new Color(1f, 0.15f, 0.1f, 0.35f);
        if (shader != null && shader.name == "Standard")
        {
            material.SetFloat("_Mode", 3f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
        }
        return material;
    }

    ConfigEntry<float> Step(string section, string key, float value, string description)
    {
        return Config.Bind(section, key, value, new ConfigDescription(description, null, new ConfigurationManagerAttributes
        {
            CustomDrawer = DrawStep,
            HideDefaultButton = true
        }));
    }

    static void DrawStep(ConfigEntryBase entry)
    {
        var field = (ConfigEntry<float>)entry;
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("-1", GUILayout.Width(34))) Nudge(field, -1f);
        if (GUILayout.Button("-.1", GUILayout.Width(38))) Nudge(field, -0.1f);
        if (GUILayout.Button("-.01", GUILayout.Width(42))) Nudge(field, -0.01f);
        GUILayout.Label(field.Value.ToString("0.###", CultureInfo.InvariantCulture), GUILayout.Width(72));
        if (GUILayout.Button("+.01", GUILayout.Width(42))) Nudge(field, 0.01f);
        if (GUILayout.Button("+.1", GUILayout.Width(38))) Nudge(field, 0.1f);
        if (GUILayout.Button("+1", GUILayout.Width(34))) Nudge(field, 1f);
        GUILayout.EndHorizontal();
    }

    static void Nudge(ConfigEntry<float> field, float delta)
    {
        field.Value = (float)Math.Round(field.Value + delta, 3);
    }

    ConfigEntry<T> Bind<T>(string section, string key, T value, string description, AcceptableValueBase values = null)
    {
        return Config.Bind(section, key, value, new ConfigDescription(description ?? "", values));
    }

    ConfigEntry<bool> Button(string section, string key, Action action)
    {
        return Config.Bind(section, key, false, new ConfigDescription("", null, new ConfigurationManagerAttributes
        {
            CustomDrawer = entry =>
            {
                if (GUILayout.Button(key, GUILayout.ExpandWidth(true)))
                    action();
            },
            HideDefaultButton = true
        }));
    }

    static void Set<T>(ConfigEntry<T> entry, T value)
    {
        entry.Value = value;
    }

    static void Line(StringBuilder text, string key, string value, bool comma)
    {
        text.Append("    \"").Append(key).Append("\": \"").Append(value ?? "").Append(comma ? "\",\n" : "\"\n");
    }

    static string Num(float value)
    {
        return value.ToString("0.####", CultureInfo.InvariantCulture);
    }

    static string Format(Vector3 value)
    {
        return Num(value.x) + ", " + Num(value.y) + ", " + Num(value.z);
    }

    sealed class Box
    {
        public string Id;
        public string Kind;
        public string Location;
        public Vector3 Position;
        public Vector3 Euler;
        public Vector3 Scale;
        public GameObject Object;
    }
}

sealed class ConfigurationManagerAttributes
{
    public Action<ConfigEntryBase> CustomDrawer;
    public bool? HideDefaultButton;
}
