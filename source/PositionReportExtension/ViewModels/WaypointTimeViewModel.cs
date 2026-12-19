using CommunityToolkit.Mvvm.ComponentModel;
using PositionReportExtension.Core;
using vatsys;

namespace PositionReportExtension.ViewModels;

// A waypoint column in the position report window: the name of the waypoint, and its time. The time is the ATO if the
// aircraft overflew the waypoint, or the ETO if it did not.
// A column with no waypoint has no segment. Its name and its time are empty, and its button does nothing.
public partial class WaypointTimeViewModel : ObservableObject
{
    // The time that the window shows before the controller changes it. null if there is no time.
    readonly DateTime? _originalTime;

    public FDP2.FDR.ExtractedRoute.Segment? Segment { get; }

    public string Name { get; }

    public bool HasWaypoint => Segment is not null;

    // The time that the controller selects. null if the controller does not change the time.
    public DateTime? NewTime { get; private set; }

    // The time that the time menu starts at
    public DateTime? CurrentTime => NewTime ?? _originalTime;

    [ObservableProperty] string _time;

    public WaypointTimeViewModel(FDP2.FDR.ExtractedRoute.Segment? segment)
    {
        Segment = segment;
        Name = segment?.Intersection.Name ?? string.Empty;
        _originalTime = segment is null ? null : GetTime(segment);
        _time = Times.Format(_originalTime);
    }

    public static WaypointTimeViewModel Empty() => new(null);

    public void SetTime(DateTime time)
    {
        NewTime = time;
        Time = Times.Format(time);
    }

    // vatSys uses DateTime.MaxValue for no time
    static DateTime? GetTime(FDP2.FDR.ExtractedRoute.Segment segment)
    {
        if (segment.ATO != DateTime.MaxValue)
            return segment.ATO;

        return segment.ETO == DateTime.MaxValue ? null : segment.ETO;
    }
}
