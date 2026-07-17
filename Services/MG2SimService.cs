using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    /// <summary>
    /// Discrete-event simulation of an M/G/2 queue: Poisson arrivals (via the
    /// class's tabular lookup method), a GENERAL service-time distribution
    /// (exponential / normal / uniform), rounded to the nearest whole minute,
    /// and TWO identical parallel servers.
    /// </summary>
    public static class MG2SimService
    {
        private const int NumServers = 2;

        public static MG2SimResultModel Run(double lambda, string serviceDistType, double p1, double p2)
        {
            var rng = new Random();

            // Poisson cumulative-probability table for the arrival lookup (per teacher's
            // method): keep adding rows (k = 0, 1, 2, ...) until the cumulative probability
            // reaches 1. The number of rows in that table is the number of customers.
            var cumProbs = PoissonHelper.BuildCumulativeTableUntilOne(lambda);
            int n = cumProbs.Count;

            var serverFreeAt = new double[NumServers];
            var serverGanttChainEnd = new double[NumServers];

            var rows = new List<MG2SimRow>();
            double arrivalClock = 0;
            double totalBusy = 0;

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

                // Pick the server that becomes free earliest
                int server = 0;
                for (int s = 1; s < NumServers; s++)
                    if (serverFreeAt[s] < serverFreeAt[server]) server = s;

                double startTime = Math.Max(arrival, serverFreeAt[server]);
                double endTime = startTime + serviceTime;
                double waitTime = startTime - arrival;
                double turnAround = endTime - arrival;

                totalBusy += serviceTime;
                serverFreeAt[server] = endTime;

                double ganttStart = serverGanttChainEnd[server];
                serverGanttChainEnd[server] = endTime;

                rows.Add(new MG2SimRow
                {
                    SNo = i + 1,
                    CumProb = cumProbShown,
                    CumProbLookup = cumProbLookupShown,
                    InterArrivalExp = interArrival,
                    ArrivalTime = arrival,
                    ServiceTime = serviceTime,
                    ServerAssigned = server + 1,
                    StartTime = startTime,
                    EndTime = endTime,
                    TurnAroundTime = turnAround,
                    WaitTime = waitTime,
                    ResponseTime = waitTime,
                    GanttStart = ganttStart,
                    GanttDuration = endTime - ganttStart
                });
            }

            double totalTime = rows.Max(r => r.EndTime);
            int waitingCount = rows.Count(r => r.WaitTime > 0);

            return new MG2SimResultModel
            {
                Lambda = lambda,
                ServiceDistType = serviceDistType,
                NumServers = NumServers,
                Rows = rows,
                AvgInterArrivalTime = rows.Skip(1).Average(r => r.InterArrivalExp),
                AvgServiceTime = rows.Average(r => r.ServiceTime),
                AvgWaitTime = rows.Average(r => r.WaitTime),
                AvgTurnAroundTime = rows.Average(r => r.TurnAroundTime),
                AvgResponseTime = rows.Average(r => r.ResponseTime),
                ServerUtilization = totalBusy / (totalTime * NumServers),
                ProbWaiting = (double)waitingCount / n,
                GanttStarts = rows.Select(r => r.GanttStart).ToList(),
                GanttDurations = rows.Select(r => r.GanttDuration).ToList(),
                GanttServer = rows.Select(r => r.ServerAssigned).ToList()
            };
        }
    }
}
