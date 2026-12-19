namespace Domain
{
    public class QuizVersion
    {
        public Guid Id { get; set; }

        public Guid QuizId { get; set; }

        public Quiz Quiz { get; set; } = null!;

        public int VersionNumber { get; set; }

        public int PassingScore { get; set; } = 70;

        public ContentStatus Status { get; set; } = ContentStatus.Draft;

        public DateTimeOffset? PublishedAt { get; set; }

        public Guid? PublishedByAccountId { get; set; }

        public DateTimeOffset? ArchivedAt { get; set; }

        public Guid? ArchivedByAccountId { get; set; }

        public ICollection<Question> Questions { get; set; }
            = new List<Question>();

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public Guid CreatedByAccountId { get; set; }

        public Guid UpdatedByAccountId { get; set; }
    }
}
