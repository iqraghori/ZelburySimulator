using System;
using System.Collections.Generic;

namespace ZelburySimulator.Services
{
    /// <summary>
    /// Builds and queries a Poisson cumulative-probability table, exactly the
    /// manual "tabular simulation" technique taught in class:
    ///   P(X=k) = e^-λ · λ^k / k!
    ///   CumProb(k) = Σ_{j=0}^{k} P(X=j)
    /// A random number Ran# is then looked up against this table: the smallest
    /// k such that Ran# &lt; CumProb(k) is the generated (integer) value — in
    /// this app, the whole-minute gap to the next arrival.
    /// </summary>
    public static class PoissonHelper
    {
        public static List<double> BuildCumulativeTable(double lambda, int maxK)
        {
            var cum = new List<double>();
            double sum = 0;
            double factorial = 1;
            for (int k = 0; k <= maxK; k++)
            {
                if (k > 0) factorial *= k;
                double pk = Math.Exp(-lambda) * Math.Pow(lambda, k) / factorial;
                sum += pk;
                cum.Add(Math.Min(sum, 1.0));
            }
            return cum;
        }

        /// <summary>
        /// Builds the Poisson cumulative-probability table row by row (k = 0, 1, 2, ...)
        /// and keeps adding rows until the cumulative probability reaches 1 (rounded to
        /// the given number of decimal places — the usual classroom convention of
        /// stopping the table once CumProb "hits 1.000"). This is the teacher's method:
        /// the table itself, not a number the user types in, decides how many rows
        /// (i.e. how many customers) the simulation runs for.
        /// </summary>
        public static List<double> BuildCumulativeTableUntilOne(double lambda, int decimals = 4)
        {
            var cum = new List<double>();
            double sum = 0;
            double factorial = 1;
            double threshold = 1.0 - Math.Pow(10, -decimals) / 2.0; // rounds to 1.000... at `decimals` places
            int k = 0;

            while (true)
            {
                if (k > 0) factorial *= k;
                double pk = Math.Exp(-lambda) * Math.Pow(lambda, k) / factorial;
                sum += pk;
                double rounded = Math.Round(Math.Min(sum, 1.0), decimals);
                cum.Add(rounded);

                if (rounded >= 1.0 || sum >= threshold) break;

                k++;

                // Safety net so a degenerate/huge lambda can never loop forever.
                if (k > 100000) break;
            }

            return cum;
        }

        /// <summary>Finds the smallest k such that u &lt; CumProb(k).</summary>
        public static int Lookup(double u, List<double> cumTable)
        {
            for (int k = 0; k < cumTable.Count; k++)
            {
                if (u < cumTable[k]) return k;
            }
            return cumTable.Count - 1;
        }
    }
}
