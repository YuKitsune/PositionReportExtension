using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using vatsys;

namespace PositionReportExtension.Popups;

// Opens the time menu of vatSys. The vatSys class is internal, so it is found by its name.
public static class VatSysTimeMenu
{
    const string TimeMenuTypeName = "vatsys.TimeMenu";

    // The same range as the vatSys default, in minutes before and after the seed time
    const int MinutesBefore = -90;
    const int MinutesAfter = 90;

    // Shows the menu at the screen location, and returns the time that the controller selects.
    // The menu starts at the time, or at the current time if there is no time.
    // Returns false if the controller closes the menu without a time.
    public static bool TryShow(DateTime? time, Point screenLocation, out DateTime selectedTime)
    {
        var type = typeof(MMI).Assembly.GetType(TimeMenuTypeName)
            ?? throw new MissingMemberException($"Cannot find the vatSys class {TimeMenuTypeName}");

        var selectedTimeField = type.GetField("SelectedTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new MissingMemberException($"Cannot find the field SelectedTime of the vatSys class {TimeMenuTypeName}");

        var seedTime = time ?? DateTime.UtcNow;

        // The arguments are SeedTime, TimeSelected, CancelButton, TimeCountMin and TimeCountMax
        using var menu = (Form)Activator.CreateInstance(type, seedTime, time is not null, false, MinutesBefore, MinutesAfter)!;
        menu.StartPosition = FormStartPosition.Manual;
        menu.Location = screenLocation;

        if (menu.ShowDialog() != DialogResult.OK)
        {
            selectedTime = default;
            return false;
        }

        selectedTime = (DateTime)selectedTimeField.GetValue(menu)!;
        return true;
    }
}
