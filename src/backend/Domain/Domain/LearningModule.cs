namespace Domain
{
    public class LearningModule
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public Guid CreatedByAccountId { get; set; }

        public Guid UpdatedByAccountId { get; set; }

        public ICollection<Topic> Topics { get; set; } = new List<Topic>();
    }
}
