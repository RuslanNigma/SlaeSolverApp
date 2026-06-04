using Newtonsoft.Json;

namespace SlaeSolverApp.Models
{
    public class IterationData
    {
        public int IterationNumber { get; set; }
        public double[] Solution { get; set; }
        public double Residual { get; set; }
        public string MatrixAJson { get; set; }
        public string VectorBJson { get; set; }

        public string SolutionJson => JsonConvert.SerializeObject(Solution);
    }
}
