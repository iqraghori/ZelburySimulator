using System;

namespace ZelburySimulator.Services
{
    /// <summary>
    /// Turns a distribution choice (Exponential / Normal / Uniform) plus its
    /// one or two parameters into a (rate, variance) pair, using the exact
    /// relationships from the course formula sheet:
    ///
    ///   Exponential:  rate is given directly.        variance = 1 / rate^2
    ///   Normal:       mean time + std-dev are given.  variance = std^2
    ///   Uniform:      min (a) + max (b) time given.   mean = (a+b)/2, variance = (b-a)^2 / 12
    ///
    /// Everything is resolved in the unit the user picked (sec/min/hr) and then
    /// converted to a per-minute rate and a min^2 variance, matching the
    /// convention already used across the app.
    /// </summary>
    public static class DistributionHelper
    {
        public static double ToPerMinuteRate(double rate, string unit) => unit switch
        {
            "sec" => rate * 60.0,
            "hr" => rate / 60.0,
            _ => rate
        };

        public static double VarianceToMin2(double variance, string unit) => unit switch
        {
            "sec" => variance / 3600.0,   // sec^2 -> min^2
            "hr" => variance * 3600.0,   // hr^2  -> min^2
            _ => variance
        };

        /// <summary>
        /// Resolves a distribution's rate (per minute) and variance (min^2).
        /// </summary>
        /// <param name="distType">"exponential", "normal", or "uniform"</param>
        /// <param name="p1">rate (exponential) / mean time (normal) / min time "a" (uniform)</param>
        /// <param name="p2">unused (exponential) / std dev (normal) / max time "b" (uniform)</param>
        /// <param name="unit">"sec", "min", or "hr" — applies to p1/p2 as entered</param>
        public static (double RatePerMin, double VarianceMin2) Resolve(string? distType, double p1, double p2, string unit)
        {
            double nativeRate;
            double nativeVariance;

            switch ((distType ?? "exponential").Trim().ToLowerInvariant())
            {
                case "normal":
                    {
                        double mean = p1;
                        double std = p2;
                        nativeRate = mean > 0 ? 1.0 / mean : 0;
                        nativeVariance = std * std;
                        break;
                    }
                case "uniform":
                    {
                        double a = p1;
                        double b = p2;
                        double mean = (a + b) / 2.0;
                        nativeRate = mean > 0 ? 1.0 / mean : 0;
                        nativeVariance = Math.Pow(b - a, 2) / 12.0;
                        break;
                    }
                case "exponential":
                default:
                    {
                        nativeRate = p1;
                        nativeVariance = p1 > 0 ? 1.0 / (p1 * p1) : 0;
                        break;
                    }
            }

            double ratePerMin = ToPerMinuteRate(nativeRate, unit);
            double varianceMin2 = VarianceToMin2(nativeVariance, unit);
            return (ratePerMin, varianceMin2);
        }
    }
}
