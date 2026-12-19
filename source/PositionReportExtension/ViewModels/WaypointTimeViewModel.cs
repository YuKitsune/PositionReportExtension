using CommunityToolkit.Mvvm.ComponentModel;
using PositionReportExtension.Contracts;

namespace PositionReportExtension.ViewModels;

// A waypoint column in the position report window: the name of the waypoint, and its time. The time is the ATO if the
// aircraft overflew the waypoint, or the ETO if it did not.
// A column with no waypoint is empty, and its button does nothing.
public partial class WaypointTimeViewModel : ObservableObject
{
    // null for a column with no waypoint
    public RouteWaypoint? Waypoint { get; }

    public string Name => Waypoint?.Name ?? string.Empty;

    public bool HasWaypoint => Waypoint is not null;

    // The time that the controller selects. null if the controller does not change the time.
    public DateTime? NewTime { get; private set; }

    // The time that the time menu starts at
    public DateTime? CurrentTime => NewTime ?? Waypoint?.Time;

    [ObservableProperty] string _time;

    public WaypointTimeViewModel(RouteWaypoint? waypoint)
    {
        Waypoint = waypoint;
        _time = Times.Format(waypoint?.Time);
    }

    public void SetTime(DateTime time)
    {
        NewTime = time;
        Time = Times.Format(time);
    }

    // The new time for the ApplyPositionReportRequest, or null if the controller did not change the time
    public WaypointTime? GetNewWaypointTime()
    {
        if (Waypoint is null || NewTime is not { } newTime)
        {
            return null;
        }

        return new WaypointTime(Waypoint.RouteIndex, Waypoint.Name, newTime);
    }
}
