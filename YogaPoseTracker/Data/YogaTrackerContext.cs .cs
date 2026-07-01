using System.Reflection.Emit;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using YogaPoseTracker.Models;

namespace YogaPoseTracker.Data
{
    public class YogaTrackerContext : DbContext
    {
        public YogaTrackerContext(DbContextOptions<YogaTrackerContext> options) : base(options) { }

        public DbSet<Pose> Poses { get; set; }

        public DbSet<Session> Sessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pose>().HasData(
                new Pose
                {
                    Id = 1,
                    Name = "Sphinx Pose",
                    SanskritName = "Salamba Bhujangasana",
                    Level = "Beginner",
                    Description = "A gentle backbend performed on the forearms that strengthens the spine while keeping the body grounded and supported.",
                    Benefits = "Strengthens the spine, opens the chest and shoulders, improves posture, and relieves lower back tension.",
                    HowToPerform = "1. Lie on your stomach with legs extended. 2. Place forearms on the floor with elbows under the shoulders. 3. Press forearms down and lift the chest. 4. Keep hips and legs grounded. 5. Hold and breathe steadily.",
                    Tips = "Keep shoulders relaxed away from the ears. Keep the bend gentle rather than pushing too high."
                },
                new Pose
                {
                    Id = 2,
                    Name = "Cat Pose",
                    SanskritName = "Marjaryasana",
                    Level = "Beginner",
                    Description = "A gentle spinal movement done on hands and knees, usually paired with Cow Pose to warm up the spine.",
                    Benefits = "Increases spine flexibility, stretches the back and neck, and relieves tension between the shoulder blades.",
                    HowToPerform = "1. Start on hands and knees in a tabletop position. 2. Wrists under shoulders, knees under hips. 3. Exhale and round the spine toward the ceiling. 4. Drop the head gently. 5. Return to neutral and repeat.",
                    Tips = "Move slowly with your breath. Round from the lower back upward, not just the shoulders."
                },
                new Pose 
                    {
                    Id = 3,
                    Name = "Locust Pose",
                    SanskritName = "Salabhasana",
                    Level = "Intermediate",
                    Description = "A prone backbend where the chest, arms, and legs lift off the floor, strengthening the entire back body.",
                    Benefits = "Strengthens the back, glutes, and legs, improves posture, and stimulates the abdominal organs.",
                    HowToPerform = "1. Lie on your stomach with arms alongside the body. 2. Rest the forehead on the floor. 3. Inhale and lift the chest, arms, and legs off the floor. 4. Reach back through the fingertips. 5. Hold, then release with control.",
                    Tips = "Keep the neck long and gaze down. Engage the legs rather than straining the lower back."
                },

                new Pose
                {
                    Id = 4,
                    Name = "Plank Pose",
                    SanskritName = "Phalakasana",
                    Level = "Beginner",
                    Description = "A foundational core-strengthening pose that resembles the top of a push-up, building stability throughout the body.",
                    Benefits = "Strengthens the core, arms, shoulders, and wrists, and builds overall body stability and endurance.",
                    HowToPerform = "1. Start in a tabletop position. 2. Step both feet back to straighten the legs. 3. Align shoulders over wrists. 4. Keep the body in one straight line from head to heels. 5. Engage the core and hold.",
                    Tips = "Don't let the hips sag or pike up. Press the floor away to keep the upper back broad."
                },
                new Pose
                {
                    Id = 5,
                    Name = "Cobra Pose",
                    SanskritName = "Bhujangasana",
                    Level = "Beginner",
                    Description = "A backbend that lifts the chest using the strength of the back while the hands lightly support on the floor.",
                    Benefits = "Strengthens the spine, opens the chest and lungs, stretches the abdomen, and improves spinal mobility.",
                    HowToPerform = "1. Lie on your stomach with hands under the shoulders. 2. Hug the elbows close to the body. 3. Press the tops of the feet down. 4. Inhale and lift the chest, using back strength more than the hands. 5. Keep a slight bend in the elbows.",
                    Tips = "Keep shoulders down and away from the ears. Lift from the back rather than pushing hard with the arms."
                }
            );
        }
    }
}
