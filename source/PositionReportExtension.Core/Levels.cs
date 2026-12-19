namespace PositionReportExtension.Core;

/// <summary>
/// Formats the levels in the position report window. The levels are in feet, with the same special values as vatSys.
/// </summary>
public static class Levels
{
    /// <summary>
    /// No level. The same value as <c>FDP2.FDR.LEVEL_NONE</c> in vatSys.
    /// </summary>
    public const int None = -1;

    /// <summary>
    /// Visual separation (VSA) as the cleared level. The same value as <c>FDP2.FDR.LEVEL_VSA</c> in vatSys.
    /// </summary>
    public const int VisualSeparation = 2;

    // The highest level in the vatSys CFL menu
    const int MaximumLevel = 59000;

    /// <summary>
    /// Hundreds of feet with three digits. For example, 35000 is "350", and 9500 is "095".
    /// </summary>
    public static string FormatHundredsOfFeet(int feet)
    {
        return (feet / 100).ToString("000");
    }

    /// <summary>
    /// The cleared level (CFL). One level has three digits (for example, "160"). A block level has the lower level, "B",
    /// and the upper level (for example, "150B170"). Returns an empty string if there is no cleared level.
    /// </summary>
    /// <param name="lowerFeet">The lower level of a block level, or <see cref="None"/> if the cleared level is one level.</param>
    /// <param name="upperFeet">The cleared level, or the upper level of a block level.</param>
    public static string FormatClearedLevel(int lowerFeet, int upperFeet)
    {
        if (upperFeet == None)
            return string.Empty;

        if (upperFeet == VisualSeparation)
            return "VSA";

        if (lowerFeet == None)
            return FormatHundredsOfFeet(upperFeet);

        return $"{FormatHundredsOfFeet(lowerFeet)}B{FormatHundredsOfFeet(upperFeet)}";
    }

    /// <summary>
    /// The present level (PRL) with three digits (for example, "160"). Returns an empty string if there is no present
    /// level.
    /// </summary>
    public static string FormatPresentLevel(int feet)
    {
        return feet == None ? string.Empty : FormatHundredsOfFeet(feet);
    }

    /// <summary>
    /// The levels in the level menu, from the highest level to the lowest level, the same as the vatSys CFL menu:
    /// 0 to 10,000 ft in increments of 500 ft, FL100 to FL410 in increments of 1,000 ft, and FL410 to FL590 in
    /// increments of 2,000 ft.
    /// </summary>
    public static int[] GetMenuLevels()
    {
        var levels = new List<int>();

        for (var level = 0; level < 10000; level += 500)
            levels.Add(level);

        for (var level = 10000; level < 41000; level += 1000)
            levels.Add(level);

        for (var level = 41000; level <= MaximumLevel; level += 2000)
            levels.Add(level);

        levels.Reverse();
        return levels.ToArray();
    }

    /// <summary>
    /// The level in the menu that the menu selects first: the highest menu level that is not more than the level.
    /// Returns <c>null</c> if the level is <c>null</c>, or if it is lower than all the menu levels.
    /// </summary>
    /// <param name="menuLevels">The menu levels, from the highest level to the lowest level.</param>
    /// <param name="feet">The current level.</param>
    public static int? FindMenuLevel(int[] menuLevels, int? feet)
    {
        if (feet is null)
            return null;

        foreach (var level in menuLevels)
        {
            if (level <= feet)
                return level;
        }

        return null;
    }
}
