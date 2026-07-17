using System.Collections.Generic;

namespace ZelburySimulator.Models
{
    public class MM2SimInputModel
    {
        public double Lambda { get; set; } = 2.65;
        public double Mu { get; set; } = 4.50;
    }

    public class MM2SimRow
    {
        public int SNo { get; set; }
        public double CumProb { get; set; }
        public double CumProbLookup { get; set; }
        public double InterArrivalExp { get; set; }
        public double ArrivalTime { get; set; }
        public double ServiceExp { get; set; }
        public int ServerAssigned { get; set; }
        public double StartTime { get; set; }
        public double EndTime { get; set; }
        public double TurnAroundTime { get; set; }
        public double WaitTime { get; set; }
        public double ResponseTime { get; set; }
        public double GanttStart { get; set; }
        public double GanttDuration { get; set; }
    }

    public class MM2SimResultModel
    {
        public double Lambda { get; set; }
        public double Mu { get; set; }
        public int NumServers { get; set; } = 2;
        public List<MM2SimRow> Rows { get; set; } = new();

        // Performance measures
        public double AvgInterArrivalTime { get; set; }
        public double AvgServiceTime { get; set; }
        public double AvgWaitTime { get; set; }
        public double AvgTurnAroundTime { get; set; }
        public double AvgResponseTime { get; set; }
        public double ServerUtilization { get; set; }
        public double ProbWaiting { get; set; }

        // Gantt data (per-customer, colored by server)
        public List<double> GanttStarts { get; set; } = new();
        public List<double> GanttDurations { get; set; } = new();
        public List<int> GanttServer { get; set; } = new();
    }
}