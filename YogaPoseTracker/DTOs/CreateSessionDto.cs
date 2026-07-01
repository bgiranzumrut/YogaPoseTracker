namespace YogaPoseTracker.DTOs
{
    public class CreateSessionDto
    {
        public int PoseId { get; set; }

        public DateTime Date { get; set; }

        public int DurationSeconds { get; set; }

        public bool Completed { get; set; }
        public string? Notes { get; set; }


    }
}
