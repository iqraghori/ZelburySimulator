namespace ZelburySimulator.Models
{
    public class MG1InputModel
    {
        // Arrivals are Poisson (exponential inter-arrival) in M/G/1, so lambda is just a rate.
        public double Lambda { get; set; }
        public string LambdaUnit { get; set; } = "min";

        // Service distribution: "exponential" | "normal" | "uniform"
        public string ServiceDistType { get; set; } = "exponential";
        // exponential -> rate (mu) | normal -> mean service time | uniform -> min time (a)
        public double ServiceP1 { get; set; }
        // exponential -> unused | normal -> std dev | uniform -> max time (b)
        public double ServiceP2 { get; set; }
        public string ServiceUnit { get; set; } = "min";
    }

    public class MG1ResultModel
    {
        // Inputs (resolved)
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public double SigmaSquared { get; set; }
        public string TimeUnit { get; set; } = "min";
        public string ServiceDistType { get; set; } = "exponential";

        // Results
        public double Rho { get; set; }
        public double P0 { get; set; }
        public double Lq { get; set; }
        public double Wq { get; set; }
        public double W { get; set; }
        public double L { get; set; }

        // Status
        public bool IsStable { get; set; }
        public string StabilityMessage { get; set; } = string.Empty;
    }
}
