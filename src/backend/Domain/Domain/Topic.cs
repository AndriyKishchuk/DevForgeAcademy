namespace Domain
{
    public class Topic
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public Guid LearningModuleId { get; set; }

        public LearningModule LearningModule { get; set; } = null!;

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }

        public Guid CreatedByAccountId { get; set; }

        public Guid UpdatedByAccountId { get; set; }

        public ICollection<TopicPrerequisite> Prerequisites { get; set; }
            = new List<TopicPrerequisite>();

        public ICollection<TopicPrerequisite> RequiredForTopics { get; set; }
            = new List<TopicPrerequisite>();
    }
}
