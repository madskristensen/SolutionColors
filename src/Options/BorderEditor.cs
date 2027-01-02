using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace SolutionColors.Options
{
    public class BorderEditor : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;
        }

        public override object EditValue(ITypeDescriptorContext context, System.IServiceProvider provider, object value)
        {
            BorderSettings borderSettings = value as BorderSettings;

            //if value is null -> create new
            if (value is null)
            {
                borderSettings = new BorderSettings();
            }

            if (provider.GetService(typeof(IWindowsFormsEditorService)) is IWindowsFormsEditorService svc && borderSettings != null)
            {
                using (BorderEditorDialog form = new())
                {
                    // The dialog edits the settings directly, so give it a copy that can be discarded on Cancel.
                    form.Borders = borderSettings.Clone();
                    if (svc.ShowDialog(form) == DialogResult.OK)
                    {
                        return form.Borders;
                    }
                }
            }
            return value;
        }
    }
}
