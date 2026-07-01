namespace YogaPoseTracker.Models
{
    public class Session
    {
        // Unique id for this session
        public int Id { get; set; }
        
        // Foreign - links to a Pose
        // If you did Cobra (Id 5) PoseId = 5
        public int PoseId { get; set; }

        // When you practiced 2026-06-23
        public DateTime Date { get; set; }

        public int DurationSeconds { get; set; }
        
        // How long you held it 
        public bool Completed { get; set; }
        public string? Notes {get; set;}

        // Navigating property - lets you access the full Pose
        public Pose? Pose { get; set; }
    }
}
