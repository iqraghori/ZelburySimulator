namespace ZelburySimulator.Models
{
    public class Customer
    {
        public int CustomerNo { get; set; }

        public double ArrivalTime { get; set; }

        public double ServiceTime { get; set; }

        public double StartTime { get; set; }

        public double EndTime { get; set; }

        public double WaitTime { get; set; }

        public double TurnAroundTime { get; set; }

        public double ResponseTime { get; set; }
    }
}