using System;
using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    public class GGSService
    {
        private double ComputeP0(double a, int c, double rho)
        {
            double sum = 0;
            double aPowN = 1;
            double nFact = 1;
            for (int n = 0; n < c; n++)
            {
                if (n > 0) { aPowN *= a; nFact *= n; }
                sum += aPowN / nFact;
            }
            double cFact = 1;
            for (int i = 1; i <= c; i++) cFact *= i;
            sum += Math.Pow(a, c) / (cFact * (1 - rho));
            return 1.0 / sum;
        }

        public GGSResultModel Calculate(GGSInputModel input)
        {
            int s = input.S;

            var (lam, sa2) = DistributionHelper.Resolve(
                input.ArrivalDistType, input.ArrivalP1, input.ArrivalP2, input.ArrivalUnit);

            var (m, ss2) = DistributionHelper.Resolve(
                input.ServiceDistType, input.ServiceP1, input.ServiceP2, input.ServiceUnit);

            double rho = (m > 0 && s > 0) ? lam / (s * m) : 999;

            var model = new GGSResultModel
            {
                Lambda = lam,
                Mu = m,
                S = s,
                SigmaA2 = sa2,
                SigmaS2 = ss2,
                TimeUnit = "min",
                ArrivalDistType = input.ArrivalDistType,
                ServiceDistType = input.ServiceDistType,
                Rho = rho
            };

            if (rho >= 1 || m <= 0 || s <= 0 || lam <= 0)
            {
                model.IsStable = false;
                model.ErrorMessage = $"System is UNSTABLE. ρ = {rho:F4} ≥ 1. Increase servers or reduce arrival rate.";
                return model;
            }

            // Squared CVs (Ca² = σa²·λ², Cs² = σs²·μ²)
            double ca2 = sa2 * (lam * lam);
            double cs2 = ss2 * (m * m);

            // P0 (exact Erlang-C, using the M/M/s baseline)
            double a = lam / m;
            double p0 = ComputeP0(a, s, rho);

            // Lq from the M/M/c baseline
            double cFact = 1;
            for (int i = 1; i <= s; i++) cFact *= i;
            double lqMmc = p0 * Math.Pow(a, s) * rho / (cFact * Math.Pow(1 - rho, 2));

            // Allen-Cunneen approximation: Wq = ((Ca²+Cs²)/2) · (Lq_mmc/λ)
            double wq = ((ca2 + cs2) / 2.0) * (lqMmc / lam);
            double lq = lam * wq;
            double w = wq + (1.0 / m);
            double l = lam * w;

            model.IsStable = true;
            model.StabilityMessage = $"System is STABLE. ρ = {rho:F4} < 1 ✓";
            model.Ca2 = ca2;
            model.Cs2 = cs2;
            model.P0 = p0;
            model.Lq = lq;
            model.Wq = wq;
            model.W = w;
            model.L = l;

            return model;
        }
    }
}
