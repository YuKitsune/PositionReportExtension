using PositionReportExtension.ViewModels;
using PositionReportExtension.Windows;
using vatsys;
using VatSysExtensions.Core;
using VatSysExtensions.Windows;

namespace PositionReportExtension;

// Opens the position report window of a track at the mouse cursor
public class PositionReportWindow(WindowManager windowManager, IErrorWindow errorWindow)
{
    // Returns false if the track has no flight plan, or if the controller does not have permission to change it.
    // The same as the vatSys CFL menu. isGround is true for a track in a ground (A-SMGCS) window.
    public bool TryOpen(Track track, bool isGround)
    {
        var fdr = track.GetFDR(isGround);
        if (fdr is null || !fdr.HavePermission)
            return false;

        windowManager.ShowPopup(windowHandle =>
            new PositionReportView(new PositionReportViewModel(fdr, windowHandle, errorWindow)));

        return true;
    }
}
