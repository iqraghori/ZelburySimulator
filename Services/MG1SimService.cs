using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    /// <summary>
    /// Discrete-event simulation of an M/G/1 queue: Poisson arrivals (via the
    /// class's tabular lookup method) and a GENERAL service-time distribution
    /// (exponential / normal / uniform), rounded to the nearest whole minute,
    /// on a single server.
    /// </summary>
    public static class MG1SimService
    {
        public static MG1SimResultModel Run(double lambda, string serviceDistType, double p1, double p2)
        {
            var rng = new Random();

            // Poisson cumulative-probability table for the arrival lookup (per teacher's
            // method): keep adding rows (k = 0, 1, 2, ...) until the cumulative probability
            // reaches 1. The number of rows in that table is the number of customers.
            var cumProbs = PoissonHelper.BuildCumulativeTableUntilOne(lambda);
            int n = cumProbs.Count;

            var rows = new List<MG1SimRow>();
            double serverFreeAt = 0;
            double arrivalClock = 0;
            double totalBusy = 0;
            double ganttChainEnd = 0;

            for (int i = 0; i < n; i++)
            {
                // ── Arrival: whole-minute gap looked up against the Poisson CDF table ──
                double u1 = rng.NextDouble();
                int interArrival = i == 0 ? 0 : PoissonHelper.Lookup(u1, cumProbs);
                arrivalClock += interArrival;
                double arrival = arrivalClock;

                double cumProbShown = i < cumProbs.Count ? cumProbs[i] : 1.0;
                double cumProbLookupShown = i == 0 ? 0 : (i - 1 < cumProbs.Count ? cumProbs[i - 1] : 1.0);

                // ── Service: drawn from the chosen distribution, rounded to the nearest whole minute ──
                double rawService = DistributionHelper.Sample(serviceDistType, p1, p2, rng);
                double serviceTime = Math.Max(1, Math.Round(rawService, MidpointRounding.AwayFromZero));

                double startTime = Math.Max(arrival, serverFreeAt);
                double endTime = startTime + serviceTime;
                double waitTime = startTime - arrival;
                double turnAround = endTime - arrival;

                totalBusy += serviceTime;
                serverFreeAt = endTime;

                double ganttStart = ganttChainEnd;
                ganttChainEnd = endTime;

                rows.Add(new MG1SimRow
                {
                    SNo = i + 1,
                    CumProb = cumProbShown,
                    CumProbLookup = cumProbLookupShown,
                    InterArrivalExp = interArrival,
                    ArrivalTime = arrival,
                    ServiceTime = serviceTime,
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

            return new MG1SimResultModel
            {
                Lambda = lambda,
                ServiceDistType = serviceDistType,
                Rows = rows,
                AvgInterArrivalTime = rows.Skip(1).Average(r => r.InterArrivalExp),
                AvgServiceTime = rows.Average(r => r.ServiceTime),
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
