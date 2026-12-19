using MediatR;
using vatsys;

namespace PositionReportExtension.Contracts;

/// <summary>
/// Opens the position report window of the specified flight plan.
/// The response is <c>false</c> if the track has no flight plan, or if the controller does not have permission to
/// change it (the same as the vatSys CFL menu).
/// </summary>
/// <remarks>
/// Send the request on the UI thread. The window is a modal dialog, the same as the vatSys menus, so the handler returns
/// when the window closes. The handler does not wait for anything else, so it runs on the thread that sends the request.
/// </remarks>
/// <param name="Callsign">The callsign of the FDR to open the window for.</param>
public record OpenPositionReportWindowRequest(string Callsign) : IRequest<bool>;
