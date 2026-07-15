namespace ZelburySimulator.Models
{
    public class MMSInputModel
    {
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public int S { get; set; } = 1;
        public string LambdaUnit { get; set; } = "min";
        public string MuUnit { get; set; } = "min";
    }

    public class MMSResultModel
    {
        // Inputs (raw)
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public int S { get; set; }

        // Units
        public string LambdaUnit { get; set; } = "min";
        public string MuUnit { get; set; } = "min";
        public string TimeUnit { get; set; } = "min";

        // Intermediate
        public double R { get; set; }         // offered load a = λ/μ
        public double Rho { get; set; }       // utilisation ρ = λ/(s·μ)
        public int MinServers { get; set; }
        public double P0 { get; set; }

        // Results
        public double Lq { get; set; }
        public double Wq { get; set; }
        public double W { get; set; }
        public double Ls { get; set; }        // L = Lq + λ/μ
        public double L { get; set; }         // L = λ·W  (same value, kept for consistency)

        // Status
        public bool IsStable { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string StabilityMessage { get; set; } = string.Empty;
    }
}
