using System.Windows;
using TCMSmartPharmacy.ViewModels;
namespace TCMSmartPharmacy.Views
{
    public partial class MainWindow : HandyControl.Controls.Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
