using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    /// <summary>
    /// Discrete-event simulation of an M/M/2 queue: Poisson arrivals,
    /// exponential service, TWO identical parallel servers.
    /// Each arriving customer is routed to whichever server frees up
    /// earliest (the standard "join the server that finishes soonest" rule).
    /// </summary>
    public static class MM2SimService
    {
        private const int NumServers = 2;

        public static MM2SimResultModel Run(double lambda, double mu, int n)
        {
            var rng = new Random();
            double meanInterArrival = 1.0 / lambda;
            double meanService = 1.0 / mu;

            // free-at time for each of the 2 servers
            var serverFreeAt = new double[NumServers];

            var rows = new List<MM2SimRow>();
            double clock = 0;
            double totalBusy = 0;

            for (int i = 0; i < n; i++)
            {
                // Exponential inter-arrival: -mean * ln(U)
                double u1 = rng.NextDouble();
                double interArrExp = -meanInterArrival * Math.Log(u1 == 0 ? 1e-10 : u1);

                // Exponential service time: -mean * ln(U)
                double u2 = rng.NextDouble();
                double serviceExp = -meanService * Math.Log(u2 == 0 ? 1e-10 : u2);

                clock = i == 0 ? 0 : clock + interArrExp;
                double arrival = clock;

                // Pick the server that becomes free earliest
                int server = 0;
                for (int s = 1; s < NumServers; s++)
                    if (serverFreeAt[s] < serverFreeAt[server]) server = s;

                double startTime = Math.Max(arrival, serverFreeAt[server]);
                double endTime = startTime + serviceExp;
                double waitTime = startTime - arrival;
                double turnAround = endTime - arrival;

                totalBusy += serviceExp;
                serverFreeAt[server] = endTime;

                rows.Add(new MM2SimRow
                {
                    SNo = i + 1,
                    InterArrivalExp = i == 0 ? 0 : interArrExp,
                    ArrivalTime = arrival,
                    ServiceExp = serviceExp,
                    ServerAssigned = server + 1,
                    StartTime = startTime,
                    EndTime = endTime,
                    TurnAroundTime = turnAround,
                    WaitTime = waitTime,
                    ResponseTime = waitTime
                });
            }

            double totalTime = rows.Max(r => r.EndTime);
            int waitingCount = rows.Count(r => r.WaitTime > 0);

            return new MM2SimResultModel
            {
                Lambda = lambda,
                Mu = mu,
                NumServers = NumServers,
                Rows = rows,
                AvgInterArrivalTime = rows.Skip(1).Average(r => r.InterArrivalExp),
                AvgServiceTime = rows.Average(r => r.ServiceExp),
                AvgWaitTime = rows.Average(r => r.WaitTime),
                AvgTurnAroundTime = rows.Average(r => r.TurnAroundTime),
                AvgResponseTime = rows.Average(r => r.ResponseTime),
                // total busy time across both servers, divided by total capacity available (time * servers)
                ServerUtilization = totalBusy / (totalTime * NumServers),
                ProbWaiting = (double)waitingCount / n,
                GanttStarts = rows.Select(r => r.StartTime).ToList(),
                GanttDurations = rows.Select(r => r.ServiceExp).ToList(),
                GanttServer = rows.Select(r => r.ServerAssigned).ToList()
            };
        }
    }
}
