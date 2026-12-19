using System.Collections;
using System.Reflection;
using System.Windows.Forms;
using HarmonyLib;
using MediatR;
using PositionReportExtension.Contracts;
using vatsys;
using VatSysExtensions.Core;

namespace PositionReportExtension;

/// <summary>
/// Opens the position report window when the controller right-clicks a label item that has the right-click action
/// <c>Label_PRW_Popup</c> in Labels.xml (usually the CFL). vatSys has no function for this action.
/// </summary>
/// <remarks>
/// vatSys finds the clicked label item in <c>ASDControlDX.ASD_MouseDown</c>. The patch does the same search before vatSys
/// does it: it checks the clickspots of the ASD in the same sequence, and uses the first clickspot at the mouse position.
/// </remarks>
public static class CflRightClickPatch
{
    const string HarmonyId = $"{Extension.MailboxName}.cfl-right-click";

    // The vatSys members are internal or private, so they are found by their names
    static FieldInfo _clickspotsField = null!;
    static FieldInfo _asdTypeField = null!;
    static FieldInfo _interactiveFunctionActiveField = null!;

    // vatSys calls ASD_MouseDown on the UI thread
    static IMediator? _mediator;
    static IErrorWindow? _errorWindow;

    /// <exception cref="MissingMemberException">
    /// A vatSys member is not found (for example, after a vatSys update).
    /// </exception>
    public static void Apply(IMediator mediator, IErrorWindow errorWindow)
    {
        _clickspotsField = RequireField("vatsys.ASDControlDX:clickSpots");
        _asdTypeField = RequireField("vatsys.ASDControlDX:asdType");
        _interactiveFunctionActiveField = RequireField("vatsys.MMI:ASD_INTERACTIVE_FUNCTION_ACTIVE");
        _mediator = mediator;
        _errorWindow = errorWindow;

        var method = AccessTools.Method("vatsys.ASDControlDX:ASD_MouseDown")
            ?? throw new MissingMemberException("Cannot find the vatSys method vatsys.ASDControlDX:ASD_MouseDown");

        new Harmony(HarmonyId).Patch(
            method,
            prefix: new HarmonyMethod(typeof(CflRightClickPatch), nameof(AsdMouseDownPrefix)));
    }

    public static void Remove()
    {
        new Harmony(HarmonyId).UnpatchAll(HarmonyId);
        _mediator = null;
        _errorWindow = null;
    }

    // Returns false when the window opens, so that vatSys does not also start to zoom.
    // The names of the parameters must be the same as in the vatSys method.
    static bool AsdMouseDownPrefix(object __instance, MouseEventArgs e)
    {
        if (_mediator is null || e.Button != MouseButtons.Right)
            return true;

        try
        {
            // vatSys ends the interactive functions (for example, a zoom) with a right-click
            if ((bool)_interactiveFunctionActiveField.GetValue(null)!)
                return true;

            if (FindClickspotAt(__instance, e.X, e.Y) is not { } clickspot)
                return true;

            var rightClickType = Traverse.Create(clickspot).Field("TypeMouseRight").GetValue<MMI.ClickspotTypes>();
            if (rightClickType != MMI.ClickspotTypes.Label_PRW_Popup)
                return true;

            if (Traverse.Create(clickspot).Field("Value").GetValue() is not Track track)
                return true;

            // Get the FDR from the radar track.
            var isGround = _asdTypeField.GetValue(__instance)?.ToString() == "Ground";
            if (track.GetFDR(isGround)?.Callsign is not { } callsign)
                return true;

            var opened = _mediator.Send(new OpenPositionReportWindowRequest(callsign)).GetAwaiter().GetResult();
            return !opened;
        }
        catch (Exception ex)
        {
            _errorWindow?.Show($"Cannot open the position report window: {ex.Message}");
            return true;
        }
    }

    // The first clickspot that contains the position, or null. vatSys searches the clickspots in this sequence.
    static object? FindClickspotAt(object asd, float x, float y)
    {
        if (_clickspotsField.GetValue(asd) is not IList clickspots)
            return null;

        foreach (var clickspot in clickspots.Cast<object>().ToArray())
        {
            var area = Traverse.Create(clickspot).Field("Area");
            var left = area.Property("X").GetValue<float>();
            var top = area.Property("Y").GetValue<float>();
            var width = area.Property("Width").GetValue<float>();
            var height = area.Property("Height").GetValue<float>();

            if (x >= left && x <= left + width && y >= top && y <= top + height)
                return clickspot;
        }

        return null;
    }

    static FieldInfo RequireField(string typeColonFieldName)
    {
        return AccessTools.Field(typeColonFieldName)
            ?? throw new MissingMemberException($"Cannot find the vatSys field {typeColonFieldName}");
    }
}
