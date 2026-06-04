using SlaeSolverApp.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SlaeSolverApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private int _size = 3;
        private double _epsilon = 1e-6;
        private bool _isBusy;
        private string _statusMessage;

        public ObservableCollection<ObservableCollection<double>> MatrixRows { get; set; }
        public ObservableCollection<double> VectorValues { get; set; }
        public ObservableCollection<IterationData> Iterations { get; set; }

        public int Size
        {
            get => _size;
            set
            {
                if (_size != value)
                {
                    _size = value;
                    OnPropertyChanged();
                    ResizeMatrixAndVector();
                }
            }
        }

        public double Epsilon
        {
            get => _epsilon;
            set { _epsilon = value; OnPropertyChanged(); }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            Iterations = new ObservableCollection<IterationData>();
            ResizeMatrixAndVector();
        }

        private void ResizeMatrixAndVector()
        {
            MatrixRows = new ObservableCollection<ObservableCollection<double>>();
            for (int i = 0; i < Size; i++)
            {
                var row = new ObservableCollection<double>();
                for (int j = 0; j < Size; j++)
                    row.Add(i == j ? 10.0 : 1.0); // диагональное преобладание
                MatrixRows.Add(row);
            }

            VectorValues = new ObservableCollection<double>();
            for (int i = 0; i < Size; i++)
                VectorValues.Add((i + 1) * 2.0); // 2,4,6,...

            OnPropertyChanged(nameof(MatrixRows));
            OnPropertyChanged(nameof(VectorValues));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
