using System;
using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    public class MMSService
    {
        private double Factorial(int n)
        {
            if (n <= 1) return 1;
            double result = 1;
            for (int i = 2; i <= n; i++) result *= i;
            return result;
        }

        public MMSResultModel Calculate(MMSInputModel input)
        {
            double lam = DistributionHelper.ToPerMinuteRate(input.Lambda, input.LambdaUnit);
            double m = DistributionHelper.ToPerMinuteRate(input.Mu, input.MuUnit);
            int s = input.S;

            double r = m > 0 ? lam / m : 999;              // offered load
            double rho = (m > 0 && s > 0) ? lam / (s * m) : 999;
            int minServers = (int)Math.Ceiling(r);

            var model = new MMSResultModel
            {
                Lambda = lam,
                Mu = m,
                S = s,
                LambdaUnit = "min",
                MuUnit = "min",
                TimeUnit = "min",
                R = r,
                Rho = rho,
                MinServers = minServers
            };

            if (rho >= 1 || m <= 0 || s <= 0 || lam <= 0)
            {
                model.IsStable = false;
                model.ErrorMessage = $"System is UNSTABLE. ρ = {rho:F4} ≥ 1. You need at least {minServers + 1} servers.";
                return model;
            }

            // P0 = [ Σ_{n=0}^{s-1} (r^n / n!) + (r^s / s!) · 1/(1-ρ) ]^{-1}
            double sumPart = 0;
            for (int n = 0; n <= s - 1; n++)
                sumPart += Math.Pow(r, n) / Factorial(n);

            double lastTerm = (Math.Pow(r, s) / Factorial(s)) * (1.0 / (1 - rho));
            double p0 = 1.0 / (sumPart + lastTerm);

            // Lq = P0 · r^s · ρ / (s! · (1-ρ)²)
            double lq = p0 * Math.Pow(r, s) * rho / (Factorial(s) * Math.Pow(1 - rho, 2));

            double wq = lq / lam;               // Wq = Lq / λ
            double w = wq + (1.0 / m);          // W  = Wq + 1/μ
            double ls = lq + r;                 // Ls = Lq + λ/μ
            double l = lam * w;                 // L  = λ·W  (Little's law check)

            model.IsStable = true;
            model.StabilityMessage = $"System is STABLE. ρ = {rho:F4} < 1 ✓";
            model.P0 = p0;
            model.Lq = lq;
            model.Wq = wq;
            model.W = w;
            model.Ls = ls;
            model.L = l;

            return model;
        }
    }
}
