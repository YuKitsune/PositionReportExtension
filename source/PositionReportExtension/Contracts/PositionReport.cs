namespace PositionReportExtension.Contracts;

/// <summary>
/// The values that the position report window shows. The levels are in feet, with the same special values as vatSys
/// (see <see cref="Levels"/>).
/// </summary>
/// <param name="Callsign">The callsign of the flight plan.</param>
/// <param name="ClearedLevelLower">The lower level of a block level, or <see cref="Levels.None"/>.</param>
/// <param name="ClearedLevelUpper">The cleared level, or the upper level of a block level.</param>
/// <param name="PresentLevel">The PRL, or <see cref="Levels.None"/>.</param>
/// <param name="CanChangePresentLevel">
/// <c>false</c> for a coupled track, because vatSys gets its PRL from the radar track.
/// </param>
/// <param name="HasDeviation"><c>true</c> if the flight plan has an off-track deviation (OTD).</param>
/// <param name="PreviousWaypoint">The last waypoint that the aircraft overflew, or <c>null</c>.</param>
/// <param name="NextWaypoints">The next waypoints, up to three.</param>
public record PositionReport(
    string Callsign,
    int ClearedLevelLower,
    int ClearedLevelUpper,
    int PresentLevel,
    bool CanChangePresentLevel,
    bool HasDeviation,
    RouteWaypoint? PreviousWaypoint,
    IReadOnlyList<RouteWaypoint> NextWaypoints);

/// <summary>
/// A waypoint in the route of a flight plan.
/// </summary>
/// <param name="RouteIndex">The index of the waypoint in the route.</param>
/// <param name="Name">The name of the waypoint.</param>
/// <param name="Time">The ATO if the aircraft overflew the waypoint, or the ETO. <c>null</c> if there is no time.</param>
public record RouteWaypoint(int RouteIndex, string Name, DateTime? Time);
