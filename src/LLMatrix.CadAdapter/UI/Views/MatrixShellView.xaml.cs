using System.Windows.Controls;
using LLMatrix.CadAdapter.UI.ViewModels;

namespace LLMatrix.CadAdapter.UI.Views
{
    public partial class MatrixShellView : UserControl
    {
        public MatrixShellView()
        {
            InitializeComponent();
            DataContext = new MatrixShellViewModel();
        }
    }
}
