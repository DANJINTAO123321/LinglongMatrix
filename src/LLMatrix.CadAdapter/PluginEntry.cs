using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Windows;
using LLMatrix.Ui.Views;
using System;
using System.Windows.Forms.Integration;

[assembly: ExtensionApplication(typeof(LLMatrix.CadAdapter.PluginEntry))]
[assembly: CommandClass(typeof(LLMatrix.CadAdapter.PluginEntry))]

namespace LLMatrix.CadAdapter;

public class PluginEntry : IExtensionApplication
{
    private static PaletteSet? _paletteSet;
    private static ShellView? _shellView;

    public void Initialize()
    {
        // Initialization logic
    }

    public void Terminate()
    {
        // Cleanup
    }

    [CommandMethod("LLMATRIX")]
    public void ShowPalette()
    {
        if (_paletteSet == null)
        {
            _paletteSet = new PaletteSet("Linglong Matrix", new Guid("63520612-4585-4848-8926-724330266504"));
            _shellView = new ShellView();

            var elementHost = new ElementHost
            {
                AutoSize = true,
                Child = _shellView,
                Dock = System.Windows.Forms.DockStyle.Fill
            };

            _paletteSet.Add("Main", elementHost);
            _paletteSet.Visible = true;
        }
        else
        {
            _paletteSet.Visible = true;
        }
    }
}
