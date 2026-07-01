using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YogaPoseTracker.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Poses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    SanskritName = table.Column<string>(type: "TEXT", nullable: true),
                    Level = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Benefits = table.Column<string>(type: "TEXT", nullable: true),
                    HowToPerform = table.Column<string>(type: "TEXT", nullable: true),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Tips = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Poses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PoseId = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DurationSeconds = table.Column<int>(type: "INTEGER", nullable: false),
                    Completed = table.Column<bool>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sessions_Poses_PoseId",
                        column: x => x.PoseId,
                        principalTable: "Poses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Poses",
                columns: new[] { "Id", "Benefits", "Description", "HowToPerform", "ImageUrl", "Level", "Name", "SanskritName", "Tips" },
                values: new object[,]
                {
                    { 1, "Strengthens the spine, opens the chest and shoulders, improves posture, and relieves lower back tension.", "A gentle backbend performed on the forearms that strengthens the spine while keeping the body grounded and supported.", "1. Lie on your stomach with legs extended. 2. Place forearms on the floor with elbows under the shoulders. 3. Press forearms down and lift the chest. 4. Keep hips and legs grounded. 5. Hold and breathe steadily.", null, "Beginner", "Sphinx Pose", "Salamba Bhujangasana", "Keep shoulders relaxed away from the ears. Keep the bend gentle rather than pushing too high." },
                    { 2, "Increases spine flexibility, stretches the back and neck, and relieves tension between the shoulder blades.", "A gentle spinal movement done on hands and knees, usually paired with Cow Pose to warm up the spine.", "1. Start on hands and knees in a tabletop position. 2. Wrists under shoulders, knees under hips. 3. Exhale and round the spine toward the ceiling. 4. Drop the head gently. 5. Return to neutral and repeat.", null, "Beginner", "Cat Pose", "Marjaryasana", "Move slowly with your breath. Round from the lower back upward, not just the shoulders." },
                    { 3, "Strengthens the back, glutes, and legs, improves posture, and stimulates the abdominal organs.", "A prone backbend where the chest, arms, and legs lift off the floor, strengthening the entire back body.", "1. Lie on your stomach with arms alongside the body. 2. Rest the forehead on the floor. 3. Inhale and lift the chest, arms, and legs off the floor. 4. Reach back through the fingertips. 5. Hold, then release with control.", null, "Intermediate", "Locust Pose", "Salabhasana", "Keep the neck long and gaze down. Engage the legs rather than straining the lower back." },
                    { 4, "Strengthens the core, arms, shoulders, and wrists, and builds overall body stability and endurance.", "A foundational core-strengthening pose that resembles the top of a push-up, building stability throughout the body.", "1. Start in a tabletop position. 2. Step both feet back to straighten the legs. 3. Align shoulders over wrists. 4. Keep the body in one straight line from head to heels. 5. Engage the core and hold.", null, "Beginner", "Plank Pose", "Phalakasana", "Don't let the hips sag or pike up. Press the floor away to keep the upper back broad." },
                    { 5, "Strengthens the spine, opens the chest and lungs, stretches the abdomen, and improves spinal mobility.", "A backbend that lifts the chest using the strength of the back while the hands lightly support on the floor.", "1. Lie on your stomach with hands under the shoulders. 2. Hug the elbows close to the body. 3. Press the tops of the feet down. 4. Inhale and lift the chest, using back strength more than the hands. 5. Keep a slight bend in the elbows.", null, "Beginner", "Cobra Pose", "Bhujangasana", "Keep shoulders down and away from the ears. Lift from the back rather than pushing hard with the arms." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_PoseId",
                table: "Sessions",
                column: "PoseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Poses");
        }
    }
}
