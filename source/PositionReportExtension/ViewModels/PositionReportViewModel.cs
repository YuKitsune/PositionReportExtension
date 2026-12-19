using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PositionReportExtension.Contracts;
using VatSysExtensions.Core;
using VatSysExtensions.Windows;

namespace PositionReportExtension.ViewModels;

// The position report window of a flight plan.
// The window keeps the changes until the controller presses ENTER. Then it applies all the changes to the FDR.
// ESCAPE, or a click outside the window, discards the changes.
public partial class PositionReportViewModel : ObservableObject
{
    // The number of waypoint columns after the previous waypoint
    const int NextWaypointCount = 3;

    readonly PositionReport _report;
    readonly IWindowHandle _windowHandle;
    readonly IMediator _mediator;
    readonly IErrorWindow _errorWindow;

    // The new PRL. null if the controller does not change it.
    int? _newPresentLevel;

    public string Callsign { get; }

    // The last waypoint that the aircraft overflew
    public WaypointTimeViewModel PreviousWaypoint { get; }

    // The next waypoints. There are always NextWaypointCount columns.
    public WaypointTimeViewModel[] NextWaypoints { get; }

    // The window shows the CFL, but the controller cannot change it
    public string ClearedLevel { get; }

    [ObservableProperty] string _presentLevel;

    // BACK ON ROUTE: True if ENTER removes the off-track deviation (OTD). The controller can click the button again to
    // keep the OTD.
    [ObservableProperty] bool _removeDeviation;

    // BACK ON ROUTE is available only when the FDR has an OTD
    public bool HasDeviation { get; }

    // vatSys gets the PRL of a coupled track from the radar track. So the controller can change only the PRL of a flight
    // plan track.
    public bool CanChangePresentLevel { get; }

    // True while a menu of the window is open. The time menu deactivates the window, and the window closes when it is
    // deactivated. So the window stays open while a menu is open.
    public bool IsMenuOpen { get; set; }

    public PositionReportViewModel(PositionReport report, IWindowHandle windowHandle, IMediator mediator, IErrorWindow errorWindow)
    {
        _report = report;
        _windowHandle = windowHandle;
        _mediator = mediator;
        _errorWindow = errorWindow;

        Callsign = report.Callsign;
        ClearedLevel = Levels.FormatClearedLevel(report.ClearedLevelLower, report.ClearedLevelUpper);
        _presentLevel = Levels.FormatPresentLevel(report.PresentLevel);
        CanChangePresentLevel = report.CanChangePresentLevel;
        HasDeviation = report.HasDeviation;

        PreviousWaypoint = new WaypointTimeViewModel(report.PreviousWaypoint);

        // A column with no waypoint is empty
        NextWaypoints = Enumerable.Range(0, NextWaypointCount)
            .Select(i => new WaypointTimeViewModel(i < report.NextWaypoints.Count ? report.NextWaypoints[i] : null))
            .ToArray();

        _windowHandle.BeforeClose += OnBeforeClose;
    }

    public LevelPopupViewModel CreatePresentLevelPopupViewModel(Action close)
    {
        var currentLevel = _newPresentLevel ?? (_report.PresentLevel == Levels.None ? null : (int?)_report.PresentLevel);

        return new LevelPopupViewModel(Callsign, currentLevel, level =>
        {
            _newPresentLevel = level;
            PresentLevel = Levels.FormatPresentLevel(level);
            close();
        });
    }

    // Activates the window again after a menu closes, so that ENTER and ESCAPE go to the window
    public void MenuClosed()
    {
        IsMenuOpen = false;
        _windowHandle.Focus();
    }

    public void ShowError(string message)
    {
        _errorWindow.Show(message);
    }

    // ENTER and ESCAPE go to the window. The UI thread runs the commands, so the handler can change the FDR.
    [RelayCommand]
    async Task Enter()
    {
        try
        {
            var estimatedTimes = NextWaypoints
                .Select(w => w.GetNewWaypointTime())
                .OfType<WaypointTime>()
                .ToArray();

            await _mediator.Send(new ApplyPositionReportRequest(
                Callsign,
                _newPresentLevel,
                RemoveDeviation,
                PreviousWaypoint.GetNewWaypointTime(),
                estimatedTimes));
        }
        catch (Exception ex)
        {
            _errorWindow.Show($"Cannot change the flight plan of {Callsign}: {ex.Message}");
        }

        _windowHandle.Close();
    }

    [RelayCommand]
    void Escape()
    {
        _windowHandle.Close();
    }

    void OnBeforeClose(object? sender, CancelEventArgs e)
    {
        if (IsMenuOpen)
        {
            e.Cancel = true;
        }
    }
}
