using SlaeSolverApp.Models;
using SlaeSolverApp.Services;
using Newtonsoft.Json;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SlaeSolverApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private int _size = 3;
        private double _epsilon = 1e-6;
        private bool _isBusy;
        private string _statusMessage;
        private double _progressValue;

        private CancellationTokenSource _cts;
        private DatabaseService _dbService;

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
            set
            {
                _isBusy = value;
                OnPropertyChanged();
                // Обновляем состояние команд при изменении IsBusy
                ((RelayCommand)SolveCommand).RaiseCanExecuteChanged();
                ((RelayCommand)CancelCommand).RaiseCanExecuteChanged();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public double ProgressValue
        {
            get => _progressValue;
            set { _progressValue = value; OnPropertyChanged(); }
        }

        public ICommand SolveCommand { get; }
        public ICommand CancelCommand { get; }

        public MainViewModel()
        {
            _dbService = new DatabaseService();
            Iterations = new ObservableCollection<IterationData>();
            ResizeMatrixAndVector();

            SolveCommand = new RelayCommand(Solve, () => !IsBusy);
            CancelCommand = new RelayCommand(Cancel, () => IsBusy);
        }

        private void ResizeMatrixAndVector()
        {
            MatrixRows = new ObservableCollection<ObservableCollection<double>>();
            for (int i = 0; i < Size; i++)
            {
                var row = new ObservableCollection<double>();
                for (int j = 0; j < Size; j++)
                    row.Add(i == j ? 10.0 : 1.0);
                MatrixRows.Add(row);
            }

            VectorValues = new ObservableCollection<double>();
            for (int i = 0; i < Size; i++)
                VectorValues.Add((i + 1) * 2.0);

            OnPropertyChanged(nameof(MatrixRows));
            OnPropertyChanged(nameof(VectorValues));
        }

        private async void Solve()
        {
            IsBusy = true;
            ProgressValue = 0;
            Iterations.Clear();
            StatusMessage = "Вычисление...";

            int n = Size;
            double[,] a = new double[n, n];
            double[] b = new double[n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    a[i, j] = MatrixRows[i][j];
                b[i] = VectorValues[i];
            }

            _cts = new CancellationTokenSource();

            try
            {
                var solver = new SlaSolver(a, b, Epsilon);
                var progress = new Progress<IterationData>(OnIteration);
                await solver.SolveAsync(progress, _cts.Token);

                // После завершения – подсчёт итераций через SQL
                string matrixJson = JsonConvert.SerializeObject(a);
                string vectorJson = JsonConvert.SerializeObject(b);
                int count = await _dbService.GetIterationsCountAsync(matrixJson, vectorJson);
                StatusMessage = $"Решение завершено. Итераций в БД: {count}";
            }
            catch (OperationCanceledException)
            {
                StatusMessage = "Вычисление отменено";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void Cancel()
        {
            _cts?.Cancel();
        }

        private async void OnIteration(IterationData data)
        {
            try
            {
                await _dbService.SaveIterationAsync(data);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка БД: {ex.Message}";
                Cancel();
                return;
            }

            // Обновление UI – безопасно через Dispatcher, так как callback может быть в фоновом потоке
            App.Current.Dispatcher.Invoke(() =>
            {
                Iterations.Add(data);
                ProgressValue = (double)data.IterationNumber / 5000 * 100;
                // Небольшая задержка для прокрутки списка
                // (можно оставить как есть)
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}