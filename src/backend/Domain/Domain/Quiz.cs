namespace Domain
{
    public class Quiz
    {
        public Guid Id { get; set; }

        public Guid LessonId { get; set; }

        public Lesson Lesson { get; set; } = null!;

        public ICollection<QuizVersion> Versions { get; set; }
            = new List<QuizVersion>();

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public Guid CreatedByAccountId { get; set; }

        public Guid UpdatedByAccountId { get; set; }
    }
}
