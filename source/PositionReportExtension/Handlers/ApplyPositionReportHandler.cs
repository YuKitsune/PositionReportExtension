using HarmonyLib;
using MediatR;
using PositionReportExtension.Contracts;
using vatsys;

namespace PositionReportExtension.Handlers;

public class ApplyPositionReportHandler : IRequestHandler<ApplyPositionReportRequest>
{
    public Task Handle(ApplyPositionReportRequest request, CancellationToken cancellationToken)
    {
        var fdr = FDP2.GetFDRs.FirstOrDefault(f => f.Callsign == request.Callsign)
            ?? throw new InvalidOperationException($"{request.Callsign} has no flight plan");

        if (request.PresentLevel is { } presentLevel)
        {
            FDP2.SetPRL(fdr, presentLevel);
        }

        if (request.RemoveDeviation)
        {
            fdr.OTDLeft = 0;
            fdr.OTDRight = 0;
        }

        if (request.OverflownWaypoint is { } actualTime)
        {
            var segment = FindWaypoint(fdr, actualTime);
            FDP2.PositionReport(fdr, segment, actualTime.Time, sendMessages: true);
            FDP2.SetMPR(fdr, actualTime.RouteIndex, state: false);
        }

        foreach (var estimatedTime in request.NextWaypoints)
        {
            var segment = FindWaypoint(fdr, estimatedTime);
            FDP2.SetPETO(fdr, segment, estimatedTime.Time);
            SendEstimate(fdr, segment);
        }

        return Task.CompletedTask;
    }

    // The route can change after the window opens. So check that the waypoint at the index has the same name.
    static FDP2.FDR.ExtractedRoute.Segment FindWaypoint(FDP2.FDR fdr, WaypointTime waypointTime)
    {
        var route = fdr.ParsedRoute.ToList();
        if (waypointTime.RouteIndex >= route.Count || route[waypointTime.RouteIndex].Intersection.Name != waypointTime.Name)
        {
            throw new InvalidOperationException(
                $"The route of {fdr.Callsign} changed, and it does not have {waypointTime.Name} at the same position. Open the window again.");
        }

        return route[waypointTime.RouteIndex];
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
