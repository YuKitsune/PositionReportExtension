using CommunityToolkit.Mvvm.Input;
using PositionReportExtension.Core;

namespace PositionReportExtension.ViewModels;

// The levels in the level popup, with the highest level at the top, the same as the vatSys CFL menu.
// The levels are in hundreds of feet with three digits, for example 350 and 095.
// The default level is the current level, rounded down to a level in the list.
public partial class LevelPopupViewModel
{
    readonly Action<int> _select;

    public string Callsign { get; }

    public ScrollListOption[] Options { get; }

#if DEBUG
    // For testing in the designer
    public LevelPopupViewModel()
        : this("QFA1", 37000, _ => { })
    {
    }
#endif

    // currentLevel is in feet. It is null if there is no current level.
    // select gets the level in feet that the controller selects.
    public LevelPopupViewModel(string callsign, int? currentLevel, Action<int> select)
    {
        _select = select;
        Callsign = callsign;

        var levels = Levels.GetMenuLevels();
        var defaultLevel = Levels.FindMenuLevel(levels, currentLevel);

        Options = levels
            .Select(level => new ScrollListOption(Levels.FormatHundredsOfFeet(level), level, level == defaultLevel))
            .ToArray();
    }

    [RelayCommand]
    void Select(ScrollListOption option)
    {
        _select(option.Feet);
    }
}
