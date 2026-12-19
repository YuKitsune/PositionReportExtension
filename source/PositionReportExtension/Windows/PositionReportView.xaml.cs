using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PositionReportExtension.Popups;
using PositionReportExtension.ViewModels;

namespace PositionReportExtension.Windows;

public partial class PositionReportView : UserControl
{
    readonly PositionReportViewModel _viewModel;

    public PositionReportView(PositionReportViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;

        // The window gets ENTER and ESCAPE only when it has the focus
        Loaded += (_, _) => Focus();
    }

    // Click on the CFL: Open the level popup below the CFL
    void ClearedLevel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        OpenLevelPopup(_viewModel.CreateClearedLevelPopupViewModel(CloseLevelPopup), ClearedLevelText);
    }

    // Click on the PRL: Open the level popup below the PRL
    void PresentLevel_Click(object sender, RoutedEventArgs e)
    {
        OpenLevelPopup(_viewModel.CreatePresentLevelPopupViewModel(CloseLevelPopup), (UIElement)sender);
    }

    void OpenLevelPopup(LevelPopupViewModel levelPopupViewModel, UIElement placementTarget)
    {
        _viewModel.IsMenuOpen = true;
        LevelPopup.DataContext = levelPopupViewModel;
        LevelPopupHost.PlacementTarget = placementTarget;
        LevelPopupHost.IsOpen = true;
    }

    void CloseLevelPopup()
    {
        LevelPopupHost.IsOpen = false;
    }

    // Middle click: Close the level popup
    void LevelPopupHost_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Middle)
            return;

        CloseLevelPopup();
        e.Handled = true;
    }

    void LevelPopupHost_Closed(object? sender, EventArgs e)
    {
        _viewModel.MenuClosed();
    }

    // Click on an ATO or an ETO: Open the vatSys time menu below the button.
    // vatSys calls this method on the UI thread. An exception that is not caught on the UI thread stops vatSys.
    void Time_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: WaypointTimeViewModel { HasWaypoint: true } waypoint } button)
            return;

        _viewModel.IsMenuOpen = true;
        try
        {
            var screenPoint = button.PointToScreen(new Point(0, button.ActualHeight));
            var screenLocation = new System.Drawing.Point((int)screenPoint.X, (int)screenPoint.Y);
            if (VatSysTimeMenu.TryShow(waypoint.CurrentTime, screenLocation, out var time))
                waypoint.SetTime(time);
        }
        catch (Exception ex)
        {
            _viewModel.ShowError($"Cannot open the time menu: {ex.Message}");
        }
        finally
        {
            _viewModel.MenuClosed();
        }
    }
}
