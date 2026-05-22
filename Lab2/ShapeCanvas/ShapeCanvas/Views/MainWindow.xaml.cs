using System.Windows;
using ShapeCanvas.ViewModels;

namespace ShapeCanvas.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Передаём Canvas во ViewModel после инициализации окна
            var vm = (MainViewModel)DataContext;
            Loaded += (_, _) => vm.Initialize(DrawingCanvas);
        }
    }
}
