using System.Reflection.Emit;

namespace AppState;

public class AppStateSingleton
{
    private static readonly AppStateSingleton s_instance = new AppStateSingleton();
    private int _numberOfQuestions = 0;
    private int _correctAnswers = 0;

    public readonly Random Rng = new();

    public bool CanAskHardQuestions()
    {
        if (_numberOfQuestions == 0)
        {
            return true;
        }
        return ((double)_correctAnswers / (double)_numberOfQuestions) > 0.5;
    }
    public int GetTotalQuestions()
    {
        return _numberOfQuestions;
    }
    public int GetCorrectAnswers()
    {
        return _correctAnswers;
    }
    public void SubmitQuestion(bool isCorrect)
    {
        if (isCorrect)
        {
            _correctAnswers++;
        }
        _numberOfQuestions++;
    }
    private AppStateSingleton() { }
    public void Reset()
    {
        _numberOfQuestions = 0;
        _correctAnswers = 0;
    }

    public static AppStateSingleton GetInstance()
    {
        return s_instance;
    }
    public static AppStateSingleton GetInstanceReset()
    {
        s_instance.Reset();
        Console.WriteLine($"After Reset: {s_instance.GetCorrectAnswers()}, {s_instance.GetTotalQuestions()}");
        return s_instance;
    }
}
