using PositionReportExtension.ViewModels;
using PositionReportExtension.Windows;
using vatsys;
using VatSysExtensions.Core;
using VatSysExtensions.Windows;

namespace PositionReportExtension;

// Opens the position report window of a track at the mouse cursor
public class PositionReportWindow(IErrorWindow errorWindow)
{
    // Returns false if the track has no flight plan, or if the controller does not have permission to change it.
    // The same as the vatSys CFL menu. isGround is true for a track in a ground (A-SMGCS) window.
    //
    // The window is a modal dialog, the same as the vatSys menus. The ASD takes the focus when the mouse moves over it,
    // and a popup closes when it loses the focus. While a modal dialog is open, the ASD cannot take the focus.
    // Call this method on the UI thread. It returns when the window closes.
    public bool TryOpen(Track track, bool isGround)
    {
        var fdr = track.GetFDR(isGround);
        if (fdr is null || !fdr.HavePermission)
            return false;

        using var form = new PopupForm(
            windowHandle => new PositionReportView(new PositionReportViewModel(fdr, windowHandle, errorWindow)),
            errorWindow,
            new PopupOptions());

        MMI.EnsureWindowVisible(form);
        form.ShowDialog();
        return true;
    }
}
