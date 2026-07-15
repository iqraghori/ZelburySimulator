using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    public static class MM1SimService
    {
        public static MM1SimResultModel Run(double lambda, double mu, int n)
        {
            var rng = new Random();
            double meanInterArrival = 1.0 / lambda;
            double meanService = 1.0 / mu;

            // Build Poisson cumulative probability table
            // P(X=k) = e^-lambda * lambda^k / k!
            var cumProbs = new List<double>();
            double cumSum = 0;
            for (int k = 0; k <= n + 5; k++)
            {
                double pk = Math.Exp(-lambda) * Math.Pow(lambda, k) / Factorial(k);
                cumSum += pk;
                cumProbs.Add(Math.Min(cumSum, 1.0));
            }

            var rows = new List<MM1SimRow>();
            double clock = 0;
            double serverFreeAt = 0;
            double totalBusy = 0;

            for (int i = 0; i < n; i++)
            {
                // Exponential inter-arrival: -meanInterArrival * ln(U)
                double u1 = rng.NextDouble();
                double interArrExp = -meanInterArrival * Math.Log(u1 == 0 ? 1e-10 : u1);

                // Poisson arrival number via cumulative lookup
                double u2 = rng.NextDouble();
                int poissonK = 0;
                double prevCum = 0;
                for (int k = 0; k < cumProbs.Count; k++)
                {
                    if (u2 >= prevCum && u2 < cumProbs[k]) { poissonK = k; break; }
                    prevCum = cumProbs[k];
                }

                // Exponential service time: -meanService * ln(U)
                double u3 = rng.NextDouble();
                double serviceExp = -meanService * Math.Log(u3 == 0 ? 1e-10 : u3);

                // Arrival clock
                if (i == 0)
                    clock = 0;
                else
                    clock += interArrExp;

                double arrival = clock;
                double startTime = Math.Max(arrival, serverFreeAt);
                double endTime = startTime + serviceExp;
                double waitTime = startTime - arrival;
                double turnAround = endTime - arrival;
                double responseTime = waitTime;

                totalBusy += serviceExp;
                serverFreeAt = endTime;

                rows.Add(new MM1SimRow
                {
                    SNo = i + 1,
                    CumProb = i < cumProbs.Count ? cumProbs[i] : 1.0,
                    CumProbLookup = i == 0 ? 0 : (i - 1 < cumProbs.Count ? cumProbs[i - 1] : 1.0),
                    NoOfMinBwArrivals = i,
                    InterArrivalExp = i == 0 ? 0 : interArrExp,
                    RandomPoissonArrival = arrival,
                    RandomServiceExp = serviceExp,
                    StartTime = startTime,
                    EndTime = endTime,
                    TurnAroundTime = turnAround,
                    WaitTime = waitTime,
                    ResponseTime = responseTime
                });
            }

            double totalTime = rows.Last().EndTime;
            int waitingCount = rows.Count(r => r.WaitTime > 0);

            // Gantt: starts are end times of each customer (timeline markers)
            var ganttStarts = rows.Select(r => r.StartTime).ToList();
            var ganttDurations = rows.Select(r => r.RandomServiceExp).ToList();

            return new MM1SimResultModel
            {
                Lambda = lambda,
                Mu = mu,
                Rows = rows,
                AvgInterArrivalTime = rows.Skip(1).Average(r => r.InterArrivalExp),
                AvgServiceTime = rows.Average(r => r.RandomServiceExp),
                AvgWaitTime = rows.Average(r => r.WaitTime),
                AvgTurnAroundTime = rows.Average(r => r.TurnAroundTime),
                AvgResponseTime = rows.Average(r => r.ResponseTime),
                ServerUtilization = totalBusy / totalTime,
                ProbWaiting = (double)waitingCount / n,
                GanttStarts = ganttStarts,
                GanttDurations = ganttDurations
            };
        }

        private static double Factorial(int n)
        {
            double f = 1;
            for (int i = 2; i <= n; i++) f *= i;
            return f;
        }
    }
}