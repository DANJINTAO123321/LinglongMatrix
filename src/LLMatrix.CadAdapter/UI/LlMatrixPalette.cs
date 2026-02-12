using Autodesk.AutoCAD.Windows;
using System;
using System.Windows.Forms.Integration;
using LLMatrix.CadAdapter.UI.Views;

namespace LLMatrix.CadAdapter.UI
{
    public class LlMatrixPalette
    {
        // Unique GUID for layout persistence
        private static readonly Guid PaletteGuid = new Guid("A4D8C5E1-2F9B-4A7D-9E3C-8B5F6A1D0E2F");
        
        private static PaletteSet? _paletteSet;
        private static ElementHost? _elementHost;
        private static MatrixShellView? _shellView;

        public static PaletteSet? Instance => _paletteSet;

        public static void ShowOrActivate()
        {
            if (_paletteSet == null)
            {
                _paletteSet = new PaletteSet("Linglong Matrix", PaletteGuid)
                {
                    Style = PaletteSetStyles.ShowAutoHideButton | 
                            PaletteSetStyles.ShowCloseButton | 
                            PaletteSetStyles.Snappable,
                    MinimumSize = new System.Drawing.Size(380, 500),
                    DockEnabled = DockSides.Left | DockSides.Right
                };
                
                _paletteSet.Size = new System.Drawing.Size(420, 720);
                
                // Create WPF content host
                _elementHost = new ElementHost
                {
                    AutoSize = true,
                    Dock = System.Windows.Forms.DockStyle.Fill
                };
                
                _shellView = new MatrixShellView();
                _elementHost.Child = _shellView;

                // Add to PaletteSet
                _paletteSet.Add("Home", _elementHost);
                
                // Ideally we don't nullify _paletteSet on close to preserve state/performance
                // But if required to "reset", we would need to handle specific events.
                // For now, standard singleton behavior is implemented.
            }

            _paletteSet.Visible = true;
        }
    }
}
