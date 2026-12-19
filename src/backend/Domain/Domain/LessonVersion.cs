namespace Domain
{
    public class LessonVersion
    {
        public Guid Id { get; set; }

        public Guid LessonId { get; set; }

        public Lesson Lesson { get; set; } = null!;

        public int VersionNumber { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public ContentStatus Status { get; set; } = ContentStatus.Draft;

        public DateTimeOffset? PublishedAt { get; set; }

        public Guid? PublishedByAccountId { get; set; }

        public DateTimeOffset? ArchivedAt { get; set; }

        public Guid? ArchivedByAccountId { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public Guid CreatedByAccountId { get; set; }

        public Guid UpdatedByAccountId { get; set; }
    }
}
