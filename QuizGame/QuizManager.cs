using System.Collections.Generic;

public class QuizManager
{
    public List<Question> Questions { get; private set; }
    public int CurrentIndex { get; private set; } = 0;
    public int Score { get; private set; } = 0;

    public QuizManager()
    {
        LoadQuestions();
    }

    private void LoadQuestions()
    {
        Questions = new List<Question>
        {
            new Question("Capital of Nepal?", new[] { "Delhi", "Lalitpur", "Kathmandu", "Pokhara" }, 2),
            new Question("2 + 3 = ?", new[] { "4", "5", "6", "7" }, 1),
            new Question("Sun rises in the?", new[] { "West", "North", "East", "South" }, 2)
        };
    }

    public Question GetCurrentQuestion() => Questions[CurrentIndex];

    public bool CheckAnswer(int selectedIndex)
    {
        bool isCorrect = selectedIndex == Questions[CurrentIndex].CorrectAnswerIndex;
        if (isCorrect) Score++;
        return isCorrect;
    }

    public bool MoveNext()
    {
        if (CurrentIndex + 1 < Questions.Count)
        {
            CurrentIndex++;
            return true;
        }
        return false;
    }

    public void Reset()
    {
        CurrentIndex = 0;
        Score = 0;
    }
}
