using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using System.Windows;
using LLMatrix.Ui.Views;

namespace LLMatrix.CadAdapter.Commands
{
    public class LlMatrixCommands
    {
        private static Window? _mainWindow;

        [CommandMethod("LLMATRIX")]
        public void Open()
        {
            var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            var ed = doc.Editor;

            try
            {
                ed.WriteMessage("\n[LLMATRIX] Command invoked\n");

                if (_mainWindow == null || !_mainWindow.IsLoaded)
                {
                    _mainWindow = new Window
                    {
                        Title = "LLMATRIX TEST",
                        Content = new ShellView(),
                        Width = 800,
                        Height = 600,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen,
                        Topmost = true
                    };

                    _mainWindow.Closed += (s, e) => _mainWindow = null;
                }

                Autodesk.AutoCAD.ApplicationServices.Application.ShowModelessWindow(_mainWindow);
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\n[LLMATRIX][ERROR] " + ex.ToString());
            }
        }
    }
}
