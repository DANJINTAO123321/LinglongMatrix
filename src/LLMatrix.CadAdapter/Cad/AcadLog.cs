using Autodesk.AutoCAD.ApplicationServices;

namespace LLMatrix.CadAdapter.Cad
{
    public static class AcadLog
    {
        public static void Info(string msg)
        {
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc != null)
                {
                    doc.Editor.WriteMessage($"\n[LLMATRIX] {msg}\n");
                }
            }
            catch
            {
                // Ignore errors if no active document or editor
            }
        }
    }
}
