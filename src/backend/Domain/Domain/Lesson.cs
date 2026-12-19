namespace Domain
{
    public class Lesson
    {
        public Guid Id { get; set; }

        public Guid TopicId { get; set; }

        public Topic Topic { get; set; } = null!;

        public int SortOrder { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public Guid CreatedByAccountId { get; set; }

        public Guid UpdatedByAccountId { get; set; }

        public ICollection<LessonVersion> Versions { get; set; }
            = new List<LessonVersion>();

        public Quiz? Quiz { get; set; }
    }
}
