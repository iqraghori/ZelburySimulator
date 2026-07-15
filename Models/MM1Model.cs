namespace ZelburySimulator.Models
{
    public class MM1InputModel
    {
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public string LambdaUnit { get; set; } = "min";
        public string MuUnit { get; set; } = "min";
    }

    public class MM1ResultModel
    {
        // Inputs
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public string LambdaUnit { get; set; } = "min";
        public string MuUnit { get; set; } = "min";
        public string TimeUnit { get; set; } = "min";

        // Core Results
        public double Rho { get; set; }
        public double P0 { get; set; }
        public double Lq { get; set; }
        public double L { get; set; }
        public double Wq { get; set; }
        public double W { get; set; }

        // Status
        public bool IsStable { get; set; }
        public string StabilityMessage { get; set; } = string.Empty;
    }
}