namespace Domain
{
    public class TopicPrerequisite
    {
        public Guid TopicId { get; set; }

        public Topic Topic { get; set; } = null!;

        public Guid RequiredTopicId { get; set; }

        public Topic RequiredTopic { get; set; } = null!;

        public string Description { get; set; } = string.Empty;
    }
}
