namespace FishInterperter.WPF;

using FishInterperter.WPF.ViewModel;
using System.Windows;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private FishInterperterVM _fishInterperterVM;

    public MainWindow()
    {
        _fishInterperterVM = new FishInterperterVM();
        this.DataContext = _fishInterperterVM;
        InitializeComponent();
    }
}
