namespace Domain
{
    public class QuizAttempt
    {
        public Guid Id { get; set; }

        public Guid AccountId { get; set; }

        public Guid QuizVersionId { get; set; }

        public QuizVersion QuizVersion { get; set; } = null!;

        public decimal Score { get; set; }

        public bool IsPassed { get; set; }

        public DateTimeOffset SubmittedAt { get; set; }

        public ICollection<QuizAttemptAnswer> Answers { get; set; }
            = new List<QuizAttemptAnswer>();
    }
}
