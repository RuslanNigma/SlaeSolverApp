using System;
using System.Threading;
using System.Threading.Tasks;

namespace SlaeSolverApp.Models
{
    public class SlaSolver
    {
        private readonly double[,] _a;
        private readonly double[] _b;
        private readonly double _epsilon;

        public SlaSolver(double[,] a, double[] b, double epsilon)
        {
            _a = a;
            _b = b;
            _epsilon = epsilon;
        }

        public async Task SolveAsync(IProgress<IterationData> progress, CancellationToken token)
        {
            await Task.Run(() =>
            {
                int n = _b.Length;
                double[] x = new double[n];
                double[] xNew = new double[n];
                int iter = 0;
                double maxDiff;

                do
                {
                    token.ThrowIfCancellationRequested();
                    iter++;
                    maxDiff = 0.0;

                    for (int i = 0; i < n; i++)
                    {
                        double sum = 0.0;
                        for (int j = 0; j < n; j++)
                            if (j != i) sum += _a[i, j] * x[j];
                        xNew[i] = (_b[i] - sum) / _a[i, i];
                        double diff = Math.Abs(xNew[i] - x[i]);
                        if (diff > maxDiff) maxDiff = diff;
                    }
                    Array.Copy(xNew, x, n);

                    // Невязка (норма L1)
                    double residual = 0.0;
                    for (int i = 0; i < n; i++)
                    {
                        double sum = 0.0;
                        for (int j = 0; j < n; j++) sum += _a[i, j] * x[j];
                        residual += Math.Abs(sum - _b[i]);
                    }

                    var data = new IterationData
                    {
                        IterationNumber = iter,
                        Solution = (double[])x.Clone(),
                        Residual = residual,
                        MatrixAJson = MatrixToJson(_a),
                        VectorBJson = VectorToJson(_b)
                    };
                    progress.Report(data);

                } while (maxDiff > _epsilon && iter < 5000);
            }, token);
        }

        private string MatrixToJson(double[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            var arr = new double[rows][];
            for (int i = 0; i < rows; i++)
            {
                arr[i] = new double[cols];
                for (int j = 0; j < cols; j++) arr[i][j] = m[i, j];
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(arr);
        }

        private string VectorToJson(double[] v) => Newtonsoft.Json.JsonConvert.SerializeObject(v);
    }
}