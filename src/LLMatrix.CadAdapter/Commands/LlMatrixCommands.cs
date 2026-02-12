using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using LLMatrix.CadAdapter.UI;

namespace LLMatrix.CadAdapter.Commands
{
    public class LlMatrixCommands
    {
        [CommandMethod("LLMATRIX")]
        public void Open()
        {
            var doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;
            var ed = doc.Editor;

            try
            {
                ed.WriteMessage("\n[LLMATRIX] Open Palette\n");
                LlMatrixPalette.ShowOrActivate();
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\n[LLMATRIX][ERROR] " + ex.ToString());
            }
        }
    }
}
