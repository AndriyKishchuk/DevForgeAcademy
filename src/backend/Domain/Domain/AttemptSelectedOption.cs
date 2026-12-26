namespace Domain
{
    public class AttemptSelectedOption
    {
        public Guid QuizAttemptAnswerId { get; set; }

        public QuizAttemptAnswer QuizAttemptAnswer { get; set; } = null!;

        public Guid AnswerOptionId { get; set; }

        public AnswerOption AnswerOption { get; set; } = null!;
    }
}
