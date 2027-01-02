using System.Windows.Forms;
using System.Windows.Forms.Design;
using SolutionColors.Options;

namespace SolutionColors.Test;

[TestClass]
public class BorderEditorTests
{
    [TestMethod]
    public void EditValue_WhenCanceled_LeavesOriginalSettingsUnchanged()
    {
        BorderSettings original = new BorderSettings();

        object result = new BorderEditor().EditValue(null!, new EditorService(DialogResult.Cancel), original);

        Assert.AreSame(original, result);
        AssertDefaults(original);
    }

    [TestMethod]
    public void EditValue_WhenAccepted_ReturnsEditedSettings()
    {
        BorderSettings original = new BorderSettings();
        original.BorderDetails.WidthRight = 7;

        object result = new BorderEditor().EditValue(null!, new EditorService(DialogResult.OK), original);

        BorderDetails details = ((BorderSettings)result).BorderDetails;
        Assert.AreEqual(BorderLocation.Bottom | BorderLocation.Left, details.Locations);
        Assert.AreEqual(4, details.WidthBottom);
        Assert.AreEqual(10, details.WidthLeft);
        Assert.AreEqual(7, details.WidthRight);
        Assert.AreEqual(5, details.WidthTop);
    }

    [TestMethod]
    public void EditValue_WhenAccepted_DoesNotModifyOriginalSettings()
    {
        BorderSettings original = new BorderSettings();

        object result = new BorderEditor().EditValue(null!, new EditorService(DialogResult.OK), original);

        Assert.AreNotSame(original, result);
        AssertDefaults(original);
    }

    private static void AssertDefaults(BorderSettings settings)
    {
        Assert.AreEqual(BorderLocation.Bottom, settings.BorderDetails.Locations);
        Assert.AreEqual(3, settings.BorderDetails.WidthBottom);
        Assert.AreEqual(3, settings.BorderDetails.WidthLeft);
        Assert.AreEqual(3, settings.BorderDetails.WidthRight);
        Assert.AreEqual(3, settings.BorderDetails.WidthTop);
    }

    // Edits the settings the way the dialog's controls do, then closes it with the given result.
    private sealed class EditorService(DialogResult dialogResult) : IServiceProvider, IWindowsFormsEditorService
    {
        public object? GetService(Type serviceType) => serviceType == typeof(IWindowsFormsEditorService) ? this : null;

        public DialogResult ShowDialog(Form dialog)
        {
            BorderDetails details = ((BorderEditorDialog)dialog).Borders.BorderDetails;
            details.Locations |= BorderLocation.Left;
            details.WidthBottom = 4;
            details.WidthLeft = 10;
            details.WidthTop = 5;
            return dialogResult;
        }

        public void CloseDropDown() => throw new NotSupportedException();

        public void DropDownControl(Control control) => throw new NotSupportedException();
    }
}
