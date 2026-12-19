namespace PositionReportExtension;

// The font sizes of the vatSys menus that the VatSysExtensions styles do not have
public static class Theme
{
    // The font size of the list in the vatSys CFL menu, in pixels.
    // vatSys sets this font in the CFL menu (15.75 points), and not in MMI. So the value is a copy.
    public static double MenuListFontSize { get; } = 21;
}
