using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    public static class MM1SimService
    {
        public static MM1SimResultModel Run(double lambda, double mu)
        {
            var rng = new Random();
            double meanService = 1.0 / mu;

            // Poisson cumulative-probability table for the arrival lookup (per teacher's
            // method): keep adding rows (k = 0, 1, 2, ...) until the cumulative probability
            // reaches 1. The number of rows in that table is the number of customers.
            var cumProbs = PoissonHelper.BuildCumulativeTableUntilOne(lambda);
            int n = cumProbs.Count;

            var rows = new List<MM1SimRow>();
            double serverFreeAt = 0;
            double arrivalClock = 0;
            double totalBusy = 0;
            double ganttChainEnd = 0; // running end-of-previous-block, for a continuous Gantt bar

            for (int i = 0; i < n; i++)
            {
                // ── Arrival: whole-minute gap looked up against the Poisson CDF table ──
                double u1 = rng.NextDouble();
                int interArrival = i == 0 ? 0 : PoissonHelper.Lookup(u1, cumProbs);
                arrivalClock += interArrival;
                double arrival = arrivalClock;

                double cumProbShown = i < cumProbs.Count ? cumProbs[i] : 1.0;
                double cumProbLookupShown = i == 0 ? 0 : (i - 1 < cumProbs.Count ? cumProbs[i - 1] : 1.0);

                // ── Service: exponential, rounded to the nearest whole minute ──
                double u2 = rng.NextDouble();
                double rawService = -meanService * Math.Log(u2 == 0 ? 1e-10 : u2);
                double serviceTime = Math.Max(1, Math.Round(rawService, MidpointRounding.AwayFromZero));

                double startTime = Math.Max(arrival, serverFreeAt);
                double endTime = startTime + serviceTime;
                double waitTime = startTime - arrival;
                double turnAround = endTime - arrival;

                totalBusy += serviceTime;
                serverFreeAt = endTime;

                // Continuous Gantt bar: this block runs from the end of the previous
                // block straight through to this customer's departure — no gaps.
                double ganttStart = ganttChainEnd;
                ganttChainEnd = endTime;

                rows.Add(new MM1SimRow
                {
                    SNo = i + 1,
                    CumProb = cumProbShown,
                    CumProbLookup = cumProbLookupShown,
                    NoOfMinBwArrivals = i,
                    InterArrivalExp = interArrival,
                    RandomPoissonArrival = arrival,
                    RandomServiceExp = serviceTime,
                    StartTime = startTime,
                    EndTime = endTime,
                    TurnAroundTime = turnAround,
                    WaitTime = waitTime,
                    ResponseTime = waitTime,
                    GanttStart = ganttStart,
                    GanttDuration = ganttChainEnd - ganttStart
                });
            }

            double totalTime = rows.Last().EndTime;
            int waitingCount = rows.Count(r => r.WaitTime > 0);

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
                GanttStarts = rows.Select(r => r.GanttStart).ToList(),
                GanttDurations = rows.Select(r => r.GanttDuration).ToList()
            };
        }
    }
}
