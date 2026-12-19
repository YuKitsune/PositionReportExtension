using MediatR;
using PositionReportExtension.Contracts;
using PositionReportExtension.ViewModels;
using PositionReportExtension.Windows;
using vatsys;
using VatSysExtensions.Core;
using VatSysExtensions.Windows;

namespace PositionReportExtension.Handlers;

public class OpenPositionReportWindowHandler(IMediator mediator, IErrorWindow errorWindow)
    : IRequestHandler<OpenPositionReportWindowRequest, bool>
{
    // The number of waypoints after the previous waypoint
    const int NextWaypointCount = 3;

    public Task<bool> Handle(OpenPositionReportWindowRequest request, CancellationToken cancellationToken)
    {
        var fdr = FDP2.GetFDRs.FirstOrDefault(f => f.Callsign == request.Callsign);
        if (fdr is null || !fdr.HavePermission)
        {
            return Task.FromResult(false);
        }

        // Only the waypoints of the route, the same as the vatSys Direct To menu. The other segments are the sector
        // boundaries (ZPOINT), the position reports (APRUPR), the points of a graphic reroute (REROUTE), and a trial
        // route (TRIAL).
        var overflownIndex = fdr.ParsedRoute.OverflownIndex;
        var waypoints = fdr.ParsedRoute.ToList()
            .Select((segment, index) => (Segment: segment, Index: index))
            .Where(w => w.Segment.Type == FDP2.FDR.ExtractedRoute.Segment.SegmentTypes.WAYPOINT)
            .Select(w => new RouteWaypoint(w.Index, w.Segment.Intersection.Name, GetTime(w.Segment)))
            .ToArray();

        var report = new PositionReport(
            fdr.Callsign,
            fdr.CFLLower,
            fdr.CFLUpper,
            fdr.PRL,
            CanChangePresentLevel: fdr.CoupledTrack is null,
            HasDeviation: fdr.OTDLeft != 0 || fdr.OTDRight != 0,
            PreviousWaypoint: waypoints.LastOrDefault(w => w.RouteIndex <= overflownIndex),
            NextWaypoints: waypoints.Where(w => w.RouteIndex > overflownIndex).Take(NextWaypointCount).ToArray());

        // The ASD takes the focus when the mouse moves over it, and a popup closes when it loses the focus. While a modal
        // dialog is open, the ASD cannot take the focus.
        using var form = new PopupForm(
            windowHandle => new PositionReportView(new PositionReportViewModel(report, windowHandle, mediator, errorWindow)),
            errorWindow,
            new PopupOptions());

        MMI.EnsureWindowVisible(form);
        form.ShowDialog();
        return Task.FromResult(true);
    }

    // The ATO if the aircraft overflew the waypoint, or the ETO. vatSys uses DateTime.MaxValue for no time.
    static DateTime? GetTime(FDP2.FDR.ExtractedRoute.Segment segment)
    {
        if (segment.ATO != DateTime.MaxValue)
        {
            return segment.ATO;
        }

        return segment.ETO == DateTime.MaxValue ? null : segment.ETO;
    }
}
