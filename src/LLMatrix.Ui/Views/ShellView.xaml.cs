using System.Windows.Controls;
using LLMatrix.Ui.ViewModels;

namespace LLMatrix.Ui.Views;

public partial class ShellView : UserControl
{
    public ShellView()
    {
        InitializeComponent();
        DataContext = new ShellViewModel();
    }
}
