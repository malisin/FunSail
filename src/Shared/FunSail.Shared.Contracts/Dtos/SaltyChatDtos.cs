using System;
using System.Collections.Generic;

namespace FunSail.Shared.Contracts.Dtos
{
    public class ChatMessageDto
    {
        public Guid MessageId { get; set; }
        public string SenderRole { get; set; } = "User"; // "User" or "Salty"
        public string MessageText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ChatRequestDto
    {
        public Guid ConversationId { get; set; }
        public string MessageText { get; set; } = string.Empty;
        public List<ChatMessageDto> History { get; set; } = new();
        public UserContextDto Context { get; set; } = new();
    }

    public class UserContextDto
    {
        public string AgeTier { get; set; } = "Adult"; // "Child", "Teen", "Adult"
        public string ExperienceLevel { get; set; } = "Beginner";
        public string CurrentIsland { get; set; } = "Island 1: Boat Basics";
        public int ActiveStreak { get; set; }
        public List<string> RecentQuizErrors { get; set; } = new();
    }

    public class ChatResponseDto
    {
        public Guid MessageId { get; set; }
        public string MessageText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string RecommendedLessonId { get; set; } = string.Empty;
        public string RecommendedLessonTitle { get; set; } = string.Empty;
        public bool TriggeredSafetyBanner { get; set; }
    }
}
