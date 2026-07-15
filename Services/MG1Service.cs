using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    public class MG1Service
    {
        public MG1ResultModel Calculate(MG1InputModel input)
        {
            double lam = DistributionHelper.ToPerMinuteRate(input.Lambda, input.LambdaUnit);
            var (mu, sigmaSquared) = DistributionHelper.Resolve(
                input.ServiceDistType, input.ServiceP1, input.ServiceP2, input.ServiceUnit);

            double rho = (mu > 0) ? lam / mu : 999;

            if (rho >= 1 || mu <= 0 || lam <= 0)
            {
                return new MG1ResultModel
                {
                    Lambda = lam,
                    Mu = mu,
                    SigmaSquared = sigmaSquared,
                    TimeUnit = "min",
                    ServiceDistType = input.ServiceDistType,
                    Rho = rho,
                    IsStable = false,
                    StabilityMessage = $"System is UNSTABLE. ρ = {rho:F4} ≥ 1. " +
                                       $"Arrival rate (λ={lam:F4}) must be less than service rate (μ={mu:F4})."
                };
            }

            // Pollaczek-Khinchine (P-K) Formula
            double p0 = 1 - rho;  // M/G/1: P0 = 1 - rho
            double lq = (lam * lam * sigmaSquared + rho * rho) / (2 * (1 - rho));
            double wq = lq / lam;
            double w = wq + (1.0 / mu);
            double l = lam * w;

            return new MG1ResultModel
            {
                Lambda = lam,
                Mu = mu,
                SigmaSquared = sigmaSquared,
                TimeUnit = "min",
                ServiceDistType = input.ServiceDistType,
                Rho = rho,
                P0 = p0,
                Lq = lq,
                Wq = wq,
                W = w,
                L = l,
                IsStable = true,
                StabilityMessage = $"System is STABLE. ρ = {rho:F4} < 1 ✓"
            };
        }

        public double CalculatePn(double rho, int n)
            => (1 - rho) * System.Math.Pow(rho, n);
    }
}
