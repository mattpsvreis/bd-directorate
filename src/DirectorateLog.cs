using System;
using System.Text;

namespace BlackDivision.Directorate;

/// <summary>
/// ANSI red → dark red → near-black grey for console lines.
/// </summary>
public static class DirectorateLog
{
    private const string Reset = "\u001b[0m";

    private static readonly (int R, int G, int B) Red = (196, 36, 40);
    private static readonly (int R, int G, int B) DarkRed = (92, 18, 22);
    private static readonly (int R, int G, int B) Ash = (42, 36, 38);

    public static string RedText(string message)
    {
        if (string.IsNullOrEmpty(message))
            return message;

        var span = message.AsSpan();
        var visible = 0;
        foreach (var ch in span)
        {
            if (!char.IsWhiteSpace(ch))
                visible++;
        }

        if (visible <= 1)
        {
            var (r, g, b) = Red;
            return $"\u001b[38;2;{r};{g};{b}m{message}{Reset}";
        }

        var sb = new StringBuilder(message.Length * 18);
        var index = 0;
        foreach (var ch in span)
        {
            if (char.IsWhiteSpace(ch))
            {
                sb.Append(ch);
                continue;
            }

            var t = index / (float)(visible - 1);
            var (r, g, b) = Sample(t);
            sb.Append($"\u001b[38;2;{r};{g};{b}m");
            sb.Append(ch);
            index++;
        }

        sb.Append(Reset);
        return sb.ToString();
    }

    /// <summary>0 → red, 0.45 → dark red, 1 → near-black grey.</summary>
    private static (int R, int G, int B) Sample(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        if (t < 0.45f)
            return Lerp(Red, DarkRed, t / 0.45f);
        return Lerp(DarkRed, Ash, (t - 0.45f) / 0.55f);
    }

    private static (int R, int G, int B) Lerp(
        (int R, int G, int B) a,
        (int R, int G, int B) b,
        float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return (
            (int)Math.Round(a.R + (b.R - a.R) * t),
            (int)Math.Round(a.G + (b.G - a.G) * t),
            (int)Math.Round(a.B + (b.B - a.B) * t));
    }
}
