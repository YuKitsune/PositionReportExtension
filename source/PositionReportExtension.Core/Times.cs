using System.Globalization;

namespace PositionReportExtension.Core;

/// <summary>
/// Formats the times in the position report window.
/// </summary>
public static class Times
{
    /// <summary>
    /// The time as hours and minutes (for example, "2113"). Returns an empty string if there is no time.
    /// </summary>
    public static string Format(DateTime? time)
    {
        return time?.ToString("HHmm", CultureInfo.InvariantCulture) ?? string.Empty;
    }
}
