namespace Domain
{
    public class LessonProgress
    {
        public Guid Id { get; set; }

        public Guid AccountId { get; set; }

        public Guid LessonId { get; set; }

        public Lesson Lesson { get; set; } = null!;

        public bool IsTheoryCompleted { get; set; }

        public bool IsCompleted { get; set; }

        public DateTimeOffset? CompletedAt { get; set; }
    }
}
