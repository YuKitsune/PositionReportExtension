using HarmonyLib;
using vatsys;

namespace PositionReportExtension;

// Changes the time of a waypoint in the same way as the vatSys time menu of a waypoint (MMI.OpenPETOMenu)
public static class RouteTimes
{
    // A time before the current time is an ATO: vatSys makes a position report at the waypoint, and calculates the ETOs
    // of the next waypoints again. A later time is a manual ETO (PETO), and vatSys sends it to the other controllers.
    public static void SetTime(FDP2.FDR fdr, FDP2.FDR.ExtractedRoute.Segment segment, DateTime time)
    {
        if (time < DateTime.UtcNow)
        {
            FDP2.PositionReport(fdr, segment, time, true);
            return;
        }

        FDP2.SetPETO(fdr, segment, time);
        SendEstimate(fdr, segment);
    }

    // Network.Instance and Network.SendEST are internal, so they are found by their names
    static void SendEstimate(FDP2.FDR fdr, FDP2.FDR.ExtractedRoute.Segment segment)
    {
        var network = AccessTools.Field(typeof(Network), "Instance")?.GetValue(null)
            ?? throw new MissingMemberException("Cannot find the vatSys network");

        // Network has two SendEST methods. This is the method that the vatSys time menu calls.
        var sendEstimateMethod = AccessTools.Method(
                typeof(Network),
                "SendEST",
                [typeof(FDP2.FDR), typeof(FDP2.FDR.ExtractedRoute.Segment), typeof(ClientQueryEstimateType), typeof(bool)])
            ?? throw new MissingMemberException("Cannot find the vatSys method Network.SendEST");

        sendEstimateMethod.Invoke(network, [fdr, segment, ClientQueryEstimateType.PETO, false]);
    }
}
