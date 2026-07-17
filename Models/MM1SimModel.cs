namespace ZelburySimulator.Models
{
    public class MM1SimInputModel
    {
        public double Lambda { get; set; } = 2.65;
        public double Mu { get; set; } = 7.45;
    }

    public class MM1SimRow
    {
        public int SNo { get; set; }
        public double CumProb { get; set; }
        public double CumProbLookup { get; set; }
        public int NoOfMinBwArrivals { get; set; }
        public double InterArrivalExp { get; set; }
        public double RandomPoissonArrival { get; set; }
        public double RandomServiceExp { get; set; }
        public double StartTime { get; set; }
        public double EndTime { get; set; }
        public double TurnAroundTime { get; set; }
        public double WaitTime { get; set; }
        public double ResponseTime { get; set; }
        public double GanttStart { get; set; }
        public double GanttDuration { get; set; }
    }

    public class MM1SimResultModel
    {
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public List<MM1SimRow> Rows { get; set; } = new();

        // Performance measures
        public double AvgInterArrivalTime { get; set; }
        public double AvgServiceTime { get; set; }
        public double AvgWaitTime { get; set; }
        public double AvgTurnAroundTime { get; set; }
        public double AvgResponseTime { get; set; }
        public double ServerUtilization { get; set; }
        public double ProbWaiting { get; set; }

        // Gantt data
        public List<double> GanttStarts { get; set; } = new();
        public List<double> GanttDurations { get; set; } = new();
    }
}