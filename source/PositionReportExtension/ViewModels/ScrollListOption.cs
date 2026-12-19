namespace PositionReportExtension.ViewModels;

// An option in the list of a popup. The default option is depressed. Feet is the level of the option.
public record ScrollListOption(string Text, int Feet, bool IsDefault);
