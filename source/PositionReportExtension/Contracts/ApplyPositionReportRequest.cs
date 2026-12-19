using MediatR;

namespace PositionReportExtension.Contracts;

/// <summary>
/// Applies the changes of the position report window to the flight plan.
/// </summary>
/// <remarks>
/// Send the request on the UI thread. The handler changes the FDR with the vatSys methods, and it does not wait for
/// anything, so it runs on the thread that sends the request.
/// </remarks>
/// <param name="Callsign">The callsign of the flight plan to change.</param>
/// <param name="PresentLevel">The new PRL in feet, or <c>null</c> to keep the PRL.</param>
/// <param name="RemoveDeviation"><c>true</c> to remove the off-track deviation (OTD).</param>
/// <param name="OverflownWaypoint">The new ATO of the overflown waypoint, or <c>null</c> to keep the ATO.</param>
/// <param name="NextWaypoints">The new ETOs of the next waypoints.</param>
public record ApplyPositionReportRequest(
    string Callsign,
    int? PresentLevel,
    bool RemoveDeviation,
    WaypointTime? OverflownWaypoint,
    IReadOnlyList<WaypointTime> NextWaypoints) : IRequest;

/// <summary>
/// A new time of a waypoint in the route of the flight plan.
/// </summary>
/// <param name="RouteIndex">The index of the waypoint in the route (see <see cref="RouteWaypoint"/>).</param>
/// <param name="Name">
/// The name of the waypoint. The handler checks it, so that it does not change a different waypoint if the route
/// changed after the window opened.
/// </param>
/// <param name="Time">The new time.</param>
public record WaypointTime(int RouteIndex, string Name, DateTime Time);
