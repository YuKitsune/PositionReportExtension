using vatsys;

namespace PositionReportExtension;

// Changes the times of the waypoints in the route of a flight plan.
// The changes go to the task queue of the FDR, so that vatSys does them in the sequence that the window makes them.
public static class RouteTimes
{
    // Makes a position report at the waypoint, at the time. vatSys sets the ATO of the waypoint, and calculates the ETOs
    // of the next waypoints again.
    public static void SetActualTime(FDP2.FDR fdr, FDP2.FDR.ExtractedRoute.Segment segment, DateTime time)
    {
        fdr.TaskQueue.QueueTask(() => FDP2.PositionReport(fdr, segment, time, true));
    }

    // Sets a manual ETO (a PETO) of the waypoint. When vatSys calculates the ETOs again, it keeps the PETO, and
    // calculates the ETOs of the next waypoints from it.
    public static void SetEstimatedTime(FDP2.FDR fdr, FDP2.FDR.ExtractedRoute.Segment segment, DateTime time)
    {
        fdr.TaskQueue.QueueTask(() =>
        {
            segment.ETO = time;
            segment.IsPETO = true;
            fdr.ParsedRoute.CalculateETOs(fdr.ParsedRoute.IndexOf(segment));
        });
    }
}
