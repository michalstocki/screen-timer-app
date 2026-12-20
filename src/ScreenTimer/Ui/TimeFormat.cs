using System;

namespace ScreenTimer.Ui;

internal static class TimeFormat
{
    /// <summary>For use in a sentence: "9 min 45 s", leaving out parts that are zero. Rounds up like <see cref="Clock"/>.</summary>
    public static string Words(double seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Ceiling(Math.Max(0, seconds)));
        var text = "";
        if (t.TotalHours >= 1) text += $"{(int)t.TotalHours} godz. ";
        if (t.Minutes > 0) text += $"{t.Minutes} min ";
        if (t.Seconds > 0 || text == "") text += $"{t.Seconds} s";
        return text.TrimEnd();
    }

    /// <summary>mm:ss, or h:mm:ss for an hour or more. Rounds up so 0:00 only shows at the very end.</summary>
    public static string Clock(double seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Ceiling(Math.Max(0, seconds)));
        return t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{t.Minutes:00}:{t.Seconds:00}";
    }
}
