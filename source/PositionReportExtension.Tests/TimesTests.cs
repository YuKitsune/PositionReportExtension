using PositionReportExtension.Core;
using Shouldly;

namespace PositionReportExtension.Tests;

public class TimesTests
{
    [Fact]
    public void Format_HasHoursAndMinutes()
    {
        Times.Format(new DateTime(2026, 12, 19, 21, 13, 45, DateTimeKind.Utc)).ShouldBe("2113");
        Times.Format(new DateTime(2026, 12, 19, 0, 12, 0, DateTimeKind.Utc)).ShouldBe("0012");
    }

    [Fact]
    public void Format_WithNoTime_ReturnsAnEmptyString()
    {
        Times.Format(null).ShouldBe(string.Empty);
    }
}
