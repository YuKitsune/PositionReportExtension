using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PositionReportExtension.Core;
using vatsys;
using VatSysExtensions.Core;
using VatSysExtensions.Windows;

namespace PositionReportExtension.ViewModels;

// The position report window of a flight plan.
// The window keeps the changes until the controller presses ENTER. Then it applies all the changes to the FDR.
// ESCAPE, or a click outside the window, discards the changes.
public partial class PositionReportViewModel : ObservableObject
{
    // The number of waypoints after the previous waypoint
    const int NextWaypointCount = 3;

    readonly FDP2.FDR _fdr;
    readonly IWindowHandle _windowHandle;
    readonly IErrorWindow _errorWindow;

    // The changes. null if the controller does not change the value.
    int? _newClearedLevel;
    int? _newPresentLevel;

    public string Callsign { get; }

    // The last waypoint that the aircraft overflew
    public WaypointTimeViewModel PreviousWaypoint { get; }

    // The next waypoints. There are always NextWaypointCount columns.
    public WaypointTimeViewModel[] NextWaypoints { get; }

    [ObservableProperty] string _clearedLevel;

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

    public PositionReportViewModel(FDP2.FDR fdr, IWindowHandle windowHandle, IErrorWindow errorWindow)
    {
        _fdr = fdr;
        _windowHandle = windowHandle;
        _errorWindow = errorWindow;

        Callsign = fdr.Callsign;
        _clearedLevel = Levels.FormatClearedLevel(fdr.CFLLower, fdr.CFLUpper);
        _presentLevel = Levels.FormatPresentLevel(fdr.PRL);
        CanChangePresentLevel = fdr.CoupledTrack is null;
        HasDeviation = fdr.OTDLeft != 0 || fdr.OTDRight != 0;

        // The ZPOINT segments are the sector boundaries, and not waypoints
        var route = fdr.ParsedRoute.ToList();
        var overflownIndex = fdr.ParsedRoute.OverflownIndex;
        var waypoints = route
            .Select((segment, index) => (Segment: segment, Index: index))
            .Where(w => w.Segment.Type != FDP2.FDR.ExtractedRoute.Segment.SegmentTypes.ZPOINT)
            .ToArray();

        var previous = waypoints.LastOrDefault(w => w.Index <= overflownIndex).Segment;
        PreviousWaypoint = previous is null
            ? WaypointTimeViewModel.Empty()
            : new WaypointTimeViewModel(previous);

        NextWaypoints = waypoints
            .Where(w => w.Index > overflownIndex)
            .Take(NextWaypointCount)
            .Select(w => new WaypointTimeViewModel(w.Segment))
            .Concat(Enumerable.Range(0, NextWaypointCount).Select(_ => WaypointTimeViewModel.Empty()))
            .Take(NextWaypointCount)
            .ToArray();

        _windowHandle.BeforeClose += OnBeforeClose;
    }

    // The level popup of the CFL starts at the cleared level. A block level has no default level.
    public LevelPopupViewModel CreateClearedLevelPopupViewModel(Action close)
    {
        var currentLevel = _newClearedLevel ??
            (_fdr.CFLLower == Levels.None && _fdr.CFLUpper > Levels.VisualSeparation ? (int?)_fdr.CFLUpper : null);

        return new LevelPopupViewModel(Callsign, currentLevel, level =>
        {
            _newClearedLevel = level;
            ClearedLevel = Levels.FormatClearedLevel(Levels.None, level);
            close();
        });
    }

    public LevelPopupViewModel CreatePresentLevelPopupViewModel(Action close)
    {
        var currentLevel = _newPresentLevel ?? (_fdr.PRL == Levels.None ? null : (int?)_fdr.PRL);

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

    // ENTER and ESCAPE go to the window. The UI thread runs the commands, so the window can change the FDR.
    [RelayCommand]
    void Enter()
    {
        try
        {
            Apply();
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

    void Apply()
    {
        if (_newClearedLevel is { } clearedLevel)
            FDP2.SetCFL(_fdr, FDP2.FDR.LEVEL_NONE, clearedLevel, false);

        if (_newPresentLevel is { } presentLevel)
            FDP2.SetPRL(_fdr, presentLevel);

        if (RemoveDeviation)
        {
            _fdr.OTDLeft = 0;
            _fdr.OTDRight = 0;
        }

        // A position report calculates the ETOs again. So change the times in the sequence of the route, and a manual ETO
        // stays after the position report of a waypoint before it.
        foreach (var waypoint in NextWaypoints.Prepend(PreviousWaypoint))
        {
            if (waypoint is { Segment: { } segment, NewTime: { } time })
                RouteTimes.SetTime(_fdr, segment, time);
        }

        // Disarm the missed position report (MPR) alert of the overflown waypoint. Do this after the times, because a
        // manual ETO (PETO) arms it.
        if (PreviousWaypoint.Segment is { } overflownSegment)
            FDP2.SetMPR(_fdr, _fdr.ParsedRoute.IndexOf(overflownSegment), false);
    }

    void OnBeforeClose(object? sender, CancelEventArgs e)
    {
        if (IsMenuOpen)
            e.Cancel = true;
    }
}
