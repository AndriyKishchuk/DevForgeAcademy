namespace Domain
{
    public class Question
    {
        public Guid Id { get; set; }

        public Guid QuizVersionId { get; set; }

        public QuizVersion QuizVersion { get; set; } = null!;

        public string Text { get; set; } = string.Empty;

        public QuestionType QuestionType { get; set; }

        public int SortOrder { get; set; }

        public ICollection<AnswerOption> AnswerOptions { get; set; }
            = new List<AnswerOption>();
    }
}
