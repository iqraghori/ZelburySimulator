using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    public class GG1Service
    {
        public GG1ResultModel Calculate(GG1InputModel input)
        {
            var (lam, sa2) = DistributionHelper.Resolve(
                input.ArrivalDistType, input.ArrivalP1, input.ArrivalP2, input.ArrivalUnit);

            var (m, ss2) = DistributionHelper.Resolve(
                input.ServiceDistType, input.ServiceP1, input.ServiceP2, input.ServiceUnit);

            double rho = (m > 0) ? lam / m : 999;

            if (rho >= 1 || m <= 0 || lam <= 0)
            {
                return new GG1ResultModel
                {
                    Lambda = lam,
                    Mu = m,
                    SigmaA2 = sa2,
                    SigmaS2 = ss2,
                    TimeUnit = "min",
                    ArrivalDistType = input.ArrivalDistType,
                    ServiceDistType = input.ServiceDistType,
                    Rho = rho,
                    IsStable = false,
                    StabilityMessage = $"System is UNSTABLE. ρ = {rho:F4} ≥ 1."
                };
            }

            // Ca² = σa² / (1/λ)² = σa² · λ²   |   Cs² = σs² / (1/μ)² = σs² · μ²
            double ca2 = sa2 * (lam * lam);
            double cs2 = ss2 * (m * m);

            // Kingman / G/G/1 approximation:
            // Lq = ρ²(1 + Cs²)(Ca² + ρ²Cs²) / [2(1-ρ)(1 + ρ²Cs²)]
            double rho2cs2 = rho * rho * cs2;
            double numerator = (rho * rho) * (1 + cs2) * (ca2 + rho2cs2);
            double denominator = 2.0 * (1 - rho) * (1 + rho2cs2);
            double lq = numerator / denominator;

            double wq = lq / lam;
            double w = wq + (1.0 / m);
            double l = lam * w;

            return new GG1ResultModel
            {
                Lambda = lam,
                Mu = m,
                SigmaA2 = sa2,
                SigmaS2 = ss2,
                TimeUnit = "min",
                ArrivalDistType = input.ArrivalDistType,
                ServiceDistType = input.ServiceDistType,
                Rho = rho,
                Ca2 = ca2,
                Cs2 = cs2,
                Lq = lq,
                Wq = wq,
                W = w,
                L = l,
                IsStable = true,
                StabilityMessage = $"System is STABLE. ρ = {rho:F4} < 1 ✓"
            };
        }
    }
}
