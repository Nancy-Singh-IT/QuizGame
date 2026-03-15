public class Question
{
    public string Text { get; set; }
    public string[] Options { get; set; }
    public int CorrectAnswerIndex { get; set; }

    public Question(string text, string[] options, int correctAnswerIndex)
    {
        Text = text;
        Options = options;
        CorrectAnswerIndex = correctAnswerIndex;
    }
}
