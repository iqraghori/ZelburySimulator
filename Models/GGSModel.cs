namespace ZelburySimulator.Models
{
    public class GGSInputModel
    {
        public int S { get; set; } = 1;

        // Arrival distribution: "exponential" | "normal" | "uniform" | "gamma"
        public string ArrivalDistType { get; set; } = "exponential";
        // exponential -> rate (lambda) | normal -> mean inter-arrival time | uniform -> min time (a) | gamma -> shape (k)
        public double ArrivalP1 { get; set; }
        // unused (exponential) | normal -> std dev | uniform -> max time (b) | gamma -> scale (theta)
        public double ArrivalP2 { get; set; }
        public string ArrivalUnit { get; set; } = "min";

        // Service distribution: "exponential" | "normal" | "uniform" | "gamma"
        public string ServiceDistType { get; set; } = "exponential";
        // exponential -> rate (mu) | normal -> mean service time | uniform -> min time (a) | gamma -> shape (k)
        public double ServiceP1 { get; set; }
        // unused (exponential) | normal -> std dev | uniform -> max time (b) | gamma -> scale (theta)
        public double ServiceP2 { get; set; }
        public string ServiceUnit { get; set; } = "min";
    }

    public class GGSResultModel
    {
        // Inputs (resolved)
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public int S { get; set; }
        public double SigmaA2 { get; set; }
        public double SigmaS2 { get; set; }
        public string TimeUnit { get; set; } = "min";

        public string ArrivalDistType { get; set; } = "exponential";
        public string ServiceDistType { get; set; } = "exponential";

        // Intermediate
        public double Rho { get; set; }
        public double Ca2 { get; set; }
        public double Cs2 { get; set; }
        public double P0 { get; set; }

        // Results
        public double Lq { get; set; }
        public double Wq { get; set; }
        public double W { get; set; }
        public double L { get; set; }

        // Status
        public bool IsStable { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string StabilityMessage { get; set; } = string.Empty;
    }
}
