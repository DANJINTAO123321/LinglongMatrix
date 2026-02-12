using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using System;
using System.Reflection;
using LLMatrix.CadAdapter.Commands;
using LLMatrix.CadAdapter.UI;

[assembly: ExtensionApplication(typeof(LLMatrix.CadAdapter.LlMatrixApp))]
[assembly: CommandClass(typeof(LlMatrixCommands))]

namespace LLMatrix.CadAdapter
{
    public class LlMatrixApp : IExtensionApplication
    {
        public void Initialize()
        {
            try
            {
                // Init Ribbon
                RibbonSetup.Initialize();

                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc != null)
                {
                    var ed = doc.Editor;
                    ed.WriteMessage("\n[LLMATRIX] Initialize OK\n");
                    ed.WriteMessage("\n[LLMATRIX] AutoLoad OK (CadAdapter)\n");

                    // Scan for commands in current assembly
                    var asm = Assembly.GetExecutingAssembly();
                    foreach (var type in asm.GetTypes())
                    {
                        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                        foreach (var method in methods)
                        {
                            var attr = method.GetCustomAttribute<CommandMethodAttribute>();
                            if (attr != null)
                            {
                                ed.WriteMessage($"\n[LLMATRIX] Found Command: {attr.GlobalName}\n");
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                // Fallback to debug output if Editor is not available
                System.Diagnostics.Debug.WriteLine("[LLMATRIX] Init Error: " + ex);
                try
                {
                    var doc = Application.DocumentManager.MdiActiveDocument;
                    if (doc != null)
                    {
                        doc.Editor.WriteMessage("\n[LLMATRIX][INIT ERROR] " + ex.ToString());
                    }
                }
                catch { }
            }
        }

        public void Terminate()
        {
        }
    }
}
