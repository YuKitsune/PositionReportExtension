using CommunityToolkit.Mvvm.ComponentModel;
using PositionReportExtension.Core;
using vatsys;

namespace PositionReportExtension.ViewModels;

// A waypoint column in the position report window: the name of the waypoint, and its ATO or ETO.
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

    // time is DateTime.MaxValue if the waypoint has no time. vatSys uses this value for no time.
    public WaypointTimeViewModel(FDP2.FDR.ExtractedRoute.Segment? segment, DateTime time)
    {
        Segment = segment;
        Name = segment?.Intersection.Name ?? string.Empty;
        _originalTime = time == DateTime.MaxValue ? null : time;
        _time = Times.Format(_originalTime);
    }

    public static WaypointTimeViewModel Empty() => new(null, DateTime.MaxValue);

    public void SetTime(DateTime time)
    {
        NewTime = time;
        Time = Times.Format(time);
    }
}
