using System;

namespace FunSail.Shared.Contracts.Dtos
{
    public class UserStatsDto
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public bool OnboardingCompleted { get; set; }
        public string ExperienceLevel { get; set; } = "Beginner";
        public string TargetBoatType { get; set; } = string.Empty;
        
        // Gamification metrics
        public int TotalXp { get; set; }
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public int CurrentLevel { get; set; }
        public int LevelProgressXp { get; set; }
        public int XpNeededForNextLevel { get; set; }
        public DateTime? LastCompletionDate { get; set; }
    }
}
