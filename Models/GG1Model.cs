namespace ZelburySimulator.Models
{
    public class GG1InputModel
    {
        // Arrival distribution: "exponential" | "normal" | "uniform"
        public string ArrivalDistType { get; set; } = "exponential";
        // exponential -> rate (lambda) | normal -> mean inter-arrival time | uniform -> min time (a)
        public double ArrivalP1 { get; set; }
        // exponential -> unused | normal -> std dev | uniform -> max time (b)
        public double ArrivalP2 { get; set; }
        public string ArrivalUnit { get; set; } = "min";

        // Service distribution: "exponential" | "normal" | "uniform"
        public string ServiceDistType { get; set; } = "exponential";
        // exponential -> rate (mu) | normal -> mean service time | uniform -> min time (a)
        public double ServiceP1 { get; set; }
        // exponential -> unused | normal -> std dev | uniform -> max time (b)
        public double ServiceP2 { get; set; }
        public string ServiceUnit { get; set; } = "min";
    }

    public class GG1ResultModel
    {
        // Inputs (resolved)
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public double SigmaA2 { get; set; }
        public double SigmaS2 { get; set; }
        public string TimeUnit { get; set; } = "min";

        // What the user actually chose, for display
        public string ArrivalDistType { get; set; } = "exponential";
        public string ServiceDistType { get; set; } = "exponential";

        // Intermediate
        public double Ca2 { get; set; }
        public double Cs2 { get; set; }

        // Results
        public double Rho { get; set; }
        public double Lq { get; set; }
        public double Wq { get; set; }
        public double W { get; set; }
        public double L { get; set; }

        // Status
        public bool IsStable { get; set; }
        public string StabilityMessage { get; set; } = string.Empty;
    }
}
