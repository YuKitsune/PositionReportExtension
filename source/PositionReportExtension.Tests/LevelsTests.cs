using PositionReportExtension.Core;
using Shouldly;

namespace PositionReportExtension.Tests;

public class LevelsTests
{
    [Theory]
    [InlineData(Levels.None, 16000, "160")]
    [InlineData(Levels.None, 9500, "095")]
    [InlineData(Levels.None, 500, "005")]
    [InlineData(15000, 17000, "150B170")]
    [InlineData(9000, 11000, "090B110")]
    [InlineData(Levels.None, Levels.VisualSeparation, "VSA")]
    [InlineData(Levels.None, Levels.None, "")]
    public void FormatClearedLevel_FormatsOneLevelAndBlockLevels(int lowerFeet, int upperFeet, string expected)
    {
        Levels.FormatClearedLevel(lowerFeet, upperFeet).ShouldBe(expected);
    }

    [Theory]
    [InlineData(16000, "160")]
    [InlineData(8000, "080")]
    [InlineData(Levels.None, "")]
    public void FormatPresentLevel_HasThreeDigits(int feet, string expected)
    {
        Levels.FormatPresentLevel(feet).ShouldBe(expected);
    }

    [Fact]
    public void GetMenuLevels_IsTheSameAsTheVatSysCflMenu()
    {
        var levels = Levels.GetMenuLevels();

        levels.First().ShouldBe(59000);
        levels.Last().ShouldBe(0);
        levels.ShouldContain(9500);
        levels.ShouldNotContain(10500);
        levels.ShouldContain(40000);
        levels.ShouldContain(43000);
        levels.ShouldNotContain(42000);
        levels.ShouldBe(levels.OrderByDescending(l => l).ToArray());
    }

    [Theory]
    [InlineData(16000, 16000)]
    [InlineData(16400, 16000)]
    [InlineData(9700, 9500)]
    [InlineData(70000, 59000)]
    public void FindMenuLevel_FindsTheMenuLevelAtOrBelowTheLevel(int feet, int expected)
    {
        Levels.FindMenuLevel(Levels.GetMenuLevels(), feet).ShouldBe(expected);
    }

    [Fact]
    public void FindMenuLevel_WithNoLevel_ReturnsNull()
    {
        Levels.FindMenuLevel(Levels.GetMenuLevels(), null).ShouldBeNull();
    }
}
