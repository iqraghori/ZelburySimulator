using ZelburySimulator.Models;

namespace ZelburySimulator.Services
{
    /// <summary>
    /// Discrete-event simulation of an M/G/2 queue: Poisson arrivals
    /// (exponential inter-arrival), a GENERAL service-time distribution
    /// (exponential / normal / uniform, chosen by the user), and TWO
    /// identical parallel servers. Same server-assignment rule as MM2:
    /// route each customer to whichever server frees up earliest.
    /// </summary>
    public static class MG2SimService
    {
        private const int NumServers = 2;

        public static MG2SimResultModel Run(double lambda, string serviceDistType, double p1, double p2, int n)
        {
            var rng = new Random();
            double meanInterArrival = 1.0 / lambda;

            var serverFreeAt = new double[NumServers];
            var rows = new List<MG2SimRow>();
            double clock = 0;
            double totalBusy = 0;

            for (int i = 0; i < n; i++)
            {
                // Exponential inter-arrival: -mean * ln(U)  (Poisson arrival process)
                double u1 = rng.NextDouble();
                double interArrExp = -meanInterArrival * Math.Log(u1 == 0 ? 1e-10 : u1);

                // Service time drawn from the chosen General distribution
                double serviceTime = GenerateServiceTime(serviceDistType, p1, p2, rng);

                clock = i == 0 ? 0 : clock + interArrExp;
                double arrival = clock;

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

                rows.Add(new MG2SimRow
                {
                    SNo = i + 1,
                    InterArrivalExp = i == 0 ? 0 : interArrExp,
                    ArrivalTime = arrival,
                    ServiceTime = serviceTime,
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
                GanttStarts = rows.Select(r => r.StartTime).ToList(),
                GanttDurations = rows.Select(r => r.ServiceTime).ToList(),
                GanttServer = rows.Select(r => r.ServerAssigned).ToList()
            };
        }

        /// <summary>
        /// Draws one random service time from the chosen distribution.
        /// normal  -> Box-Muller transform, mean=p1, std=p2 (clamped to a tiny positive floor)
        /// uniform -> a=p1, b=p2
        /// exponential -> rate=p1 (mean = 1/p1)
        /// </summary>
        private static double GenerateServiceTime(string? distType, double p1, double p2, Random rng)
        {
            switch ((distType ?? "exponential").Trim().ToLowerInvariant())
            {
                case "normal":
                    {
                        double u1 = rng.NextDouble();
                        double u2 = rng.NextDouble();
                        double z = Math.Sqrt(-2.0 * Math.Log(u1 == 0 ? 1e-10 : u1)) * Math.Cos(2.0 * Math.PI * u2);
                        double value = p1 + p2 * z;
                        return value > 0.001 ? value : 0.001; // avoid zero/negative service times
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
