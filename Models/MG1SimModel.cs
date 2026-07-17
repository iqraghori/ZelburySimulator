namespace ZelburySimulator.Models
{
    public class MG1SimInputModel
    {
        public double Lambda { get; set; } = 2.65;

        // Service distribution: "exponential" | "normal" | "uniform"
        public string ServiceDistType { get; set; } = "normal";

        // exponential -> rate (mu) | normal -> mean service time | uniform -> min time (a)
        public double ServiceP1 { get; set; } = 0.20;

        // unused (exponential) | normal -> std dev | uniform -> max time (b)
        public double ServiceP2 { get; set; } = 0.05;
    }

    public class MG1SimRow
    {
        public int SNo { get; set; }
        public double CumProb { get; set; }
        public double CumProbLookup { get; set; }
        public double InterArrivalExp { get; set; }
        public double ArrivalTime { get; set; }
        public double ServiceTime { get; set; }
        public double StartTime { get; set; }
        public double EndTime { get; set; }
        public double TurnAroundTime { get; set; }
        public double WaitTime { get; set; }
        public double ResponseTime { get; set; }
        public double GanttStart { get; set; }
        public double GanttDuration { get; set; }
    }

    public class MG1SimResultModel
    {
        public double Lambda { get; set; }
        public string ServiceDistType { get; set; } = "normal";
        public List<MG1SimRow> Rows { get; set; } = new();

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
