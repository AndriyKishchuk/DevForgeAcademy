namespace Domain
{
    public class QuizAttemptAnswer
    {
        public Guid Id { get; set; }

        public Guid QuizAttemptId { get; set; }

        public QuizAttempt QuizAttempt { get; set; } = null!;

        public Guid QuestionId { get; set; }

        public Question Question { get; set; } = null!;

        public bool IsCorrect { get; set; }

        public ICollection<AttemptSelectedOption> SelectedOptions { get; set; }
            = new List<AttemptSelectedOption>();
    }
}
