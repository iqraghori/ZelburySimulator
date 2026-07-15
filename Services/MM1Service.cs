using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    public class MM1Service
    {
        public MM1ResultModel Calculate(double lambda, double mu,
                                        string lambdaUnit, string muUnit)
        {
            // Convert both rates to per-minute before computing
            double lam = DistributionHelper.ToPerMinuteRate(lambda, lambdaUnit);
            double m = DistributionHelper.ToPerMinuteRate(mu, muUnit);
            double rho = lam / m;

            if (rho >= 1)
            {
                return new MM1ResultModel
                {
                    Lambda = lambda,
                    Mu = mu,
                    LambdaUnit = lambdaUnit,
                    MuUnit = muUnit,
                    TimeUnit = "min",
                    Rho = rho,
                    IsStable = false,
                    StabilityMessage = $"System is UNSTABLE. ρ = {rho:F4} ≥ 1."
                };
            }

            double p0 = 1 - rho;
            double lq = (rho * rho) / (1 - rho);
            double l = rho / (1 - rho);
            double wq = lq / lam;          // in minutes
            double w = wq + (1.0 / m);   // in minutes

            return new MM1ResultModel
            {
                Lambda = lambda,
                Mu = mu,
                LambdaUnit = lambdaUnit,
                MuUnit = muUnit,
                TimeUnit = "min",
                Rho = rho,
                P0 = p0,
                Lq = lq,
                L = l,
                Wq = wq,
                W = w,
                IsStable = true,
                StabilityMessage = $"System is STABLE. ρ = {rho:F4} < 1 ✓"
            };
        }

        public double CalculatePn(double rho, int n)
            => (1 - rho) * Math.Pow(rho, n);
    }
}