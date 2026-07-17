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
                case "gamma":
                    {
                        // p1 = shape (k), p2 = scale (theta). mean = k*theta, variance = k*theta^2
                        double shape = p1;
                        double scale = p2;
                        double mean = shape * scale;
                        nativeRate = mean > 0 ? 1.0 / mean : 0;
                        nativeVariance = shape * scale * scale;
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

        /// <summary>
        /// Draws one random variate from the chosen distribution, for use in
        /// discrete-event (row-by-row) simulations. Matches the course's
        /// random-number-generation formulas exactly:
        ///   Exponential: -mean · ln(Ran#)              (mean = 1/rate, p1 = rate)
        ///   Normal:      mu + sigma·sqrt(-2ln(Ran#))·cos(2*pi*Ran#)   (Box-Muller; p1=mean, p2=std)
        ///   Uniform:     a + (b-a)·Ran#                 (p1 = a, p2 = b)
        /// </summary>
        public static double Sample(string? distType, double p1, double p2, Random rng)
        {
            switch ((distType ?? "exponential").Trim().ToLowerInvariant())
            {
                case "normal":
                    {
                        double u1 = rng.NextDouble();
                        double u2 = rng.NextDouble();
                        double z = Math.Sqrt(-2.0 * Math.Log(u1 == 0 ? 1e-10 : u1)) * Math.Cos(2.0 * Math.PI * u2);
                        double value = p1 + p2 * z;
                        return value > 0.001 ? value : 0.001; // avoid zero/negative times
                    }
                case "uniform":
                    {
                        double a = p1, b = p2;
                        double u = rng.NextDouble();
                        return a + (b - a) * u;
                    }
                case "exponential":
                default:
                    {
                        double mean = p1 > 0 ? 1.0 / p1 : 1.0;
                        double u = rng.NextDouble();
                        return -mean * Math.Log(u == 0 ? 1e-10 : u);
                    }
            }
        }
    }
}
