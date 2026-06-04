using System.Windows;
using System.Windows.Controls;
using SlaeSolverApp.ViewModels;

namespace SlaeSolverApp
{
    public partial class MainWindow : Window
    {
        private MainViewModel ViewModel => (MainViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
            UpdateMatrixAndVectorDisplay();

            // Подписка на изменение размера для обновления отображения
            ((MainViewModel)DataContext).PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.Size))
                    UpdateMatrixAndVectorDisplay();
            };
        }

        private void UpdateMatrixAndVectorDisplay()
        {
            MatrixGrid.ItemsSource = ViewModel.MatrixRows;
            MatrixGrid.Columns.Clear();
            if (ViewModel.MatrixRows.Count > 0)
            {
                int cols = ViewModel.MatrixRows[0].Count;
                for (int j = 0; j < cols; j++)
                {
                    var col = new DataGridTextColumn
                    {
                        Header = (j + 1).ToString(),
                        Binding = new System.Windows.Data.Binding($"[{j}]")
                    };
                    MatrixGrid.Columns.Add(col);
                }
            }
            VectorControl.ItemsSource = ViewModel.VectorValues;
        }
    }
}