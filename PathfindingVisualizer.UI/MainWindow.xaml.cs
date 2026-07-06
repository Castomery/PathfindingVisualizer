using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PathfindingVisualizer.UI.ViewModels;

namespace PathfindingVisualizer.UI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private bool _isDrawing = false;
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new GridViewModel(20, 20);
    }

    private void Cell_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _isDrawing = true;
        HandleCellAction(sender);
    }

    private void Cell_MouseEnter(object sender, MouseEventArgs e)
    {
        if (_isDrawing)
        {
            HandleCellAction(sender);
        }
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);
        _isDrawing = false;
    }

    private void HandleCellAction(object sender)
    {
        var border = (FrameworkElement)sender;
        var cellViewModel = (CellViewModel)border.DataContext;

        var gridViewModel = (GridViewModel)DataContext;

        if (gridViewModel.CellClickCommand.CanExecute(cellViewModel))
        {
            gridViewModel.CellClickCommand.Execute(cellViewModel);
        }
    }
}