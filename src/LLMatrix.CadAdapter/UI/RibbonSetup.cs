using System;
using System.Reflection;
using System.Windows.Input;
using Autodesk.AutoCAD.ApplicationServices;

namespace LLMatrix.CadAdapter.UI
{
    public class RibbonSetup
    {
        public static void Initialize()
        {
            try
            {
                // Dynamic loading of AdWindows to avoid build dependency
                Assembly adWindows = null;
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (asm.GetName().Name == "AdWindows")
                    {
                        adWindows = asm;
                        break;
                    }
                }

                if (adWindows == null) return;

                Type compMgrType = adWindows.GetType("Autodesk.Windows.ComponentManager");
                if (compMgrType == null) return;

                PropertyInfo ribbonProp = compMgrType.GetProperty("Ribbon");
                object ribbon = ribbonProp.GetValue(null);

                if (ribbon != null)
                {
                    AddRibbonUI(ribbon, adWindows);
                }
                
                // Note: In a full implementation we should also subscribe to RibbonCreated
                // but for NETLOAD scenarios the ribbon is usually ready.
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Ribbon Init Error: " + ex);
            }
        }

        private static void AddRibbonUI(object ribbonControl, Assembly adWindows)
        {
            dynamic ribbon = ribbonControl;
            
            // Check if tab already exists
            foreach (var tab in ribbon.Tabs)
            {
                if (tab.Id == "ID_TabLinglong") return;
            }

            // Create Tab
            Type tabType = adWindows.GetType("Autodesk.Windows.RibbonTab");
            dynamic tabObj = Activator.CreateInstance(tabType);
            tabObj.Title = "Linglong";
            tabObj.Id = "ID_TabLinglong";
            
            // Create Panel
            Type panelType = adWindows.GetType("Autodesk.Windows.RibbonPanel");
            dynamic panelObj = Activator.CreateInstance(panelType);
            
            Type sourceType = adWindows.GetType("Autodesk.Windows.RibbonPanelSource");
            dynamic panelSource = Activator.CreateInstance(sourceType);
            panelSource.Title = "Matrix";
            panelObj.Source = panelSource;

            // Create Button
            Type buttonType = adWindows.GetType("Autodesk.Windows.RibbonButton");
            dynamic button = Activator.CreateInstance(buttonType);
            button.Text = "矩阵面板";
            button.ShowText = true;
            // RibbonItemSize.Large = 1
            button.Size = 1; 
            // Orientation.Vertical = 1
            button.Orientation = 1; 
            button.CommandHandler = new RelayCommand(ExecuteMatrix);

            panelSource.Items.Add(button);
            tabObj.Panels.Add(panelObj);
            ribbon.Tabs.Add(tabObj);
        }

        private static void ExecuteMatrix(object parameter)
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc != null)
            {
                doc.SendStringToExecute("LLMATRIX ", true, false, false);
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        public RelayCommand(Action<object> execute) => _execute = execute;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged { add { } remove { } }
    }
}
