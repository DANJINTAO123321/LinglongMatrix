using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LLMatrix.CadAdapter.Cad;

namespace LLMatrix.CadAdapter.UI.ViewModels
{
    public partial class MatrixShellViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _searchText = "";

        [RelayCommand]
        private void NavigateHome()
        {
            AcadLog.Info("Click: 导航-主页");
        }

        [RelayCommand]
        private void NavigateQuery()
        {
            AcadLog.Info("Click: 导航-查询");
        }

        [RelayCommand]
        private void NavigateTools()
        {
            AcadLog.Info("Click: 导航-工具");
        }

        [RelayCommand]
        private void NavigateSettings()
        {
            AcadLog.Info("Click: 导航-设置");
        }

        [RelayCommand]
        private void Export()
        {
            AcadLog.Info("Click: 常用操作-导出");
        }

        [RelayCommand]
        private void Cleanup()
        {
            AcadLog.Info("Click: 常用操作-清理");
        }

        [RelayCommand]
        private void Sync()
        {
            AcadLog.Info("Click: 常用操作-同步");
        }

        [RelayCommand]
        private void Search()
        {
            AcadLog.Info($"Click: 搜索 - {SearchText}");
        }
    }
}
