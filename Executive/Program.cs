using AppState;
using QuestionGenerator;

namespace Executive;

class Logger
{
    public static string OperatorToString(Operator op)
    {
        return op.ToString();
    }
}
internal class Program
{
    static void Main(string[] args)
    {
        QGenerator generator = new QGenerator();
        AppStateSingleton state = AppStateSingleton.GetInstance();
        Console.WriteLine("Welcome to quiz app!");
        while (true)
        {
            Question q = generator.GetNewQuestion();
            Console.WriteLine($"What is the value of {q.Operand1} {q.Op.ToString()} {q.Operand2}?");
            Console.WriteLine($"Option A: {q.Options[0]}");
            Console.WriteLine($"Option B: {q.Options[1]}");
            Console.WriteLine($"Option C: {q.Options[2]}");
            Console.WriteLine($"Option D: {q.Options[3]}");
            string answerStr = Console.ReadLine();
            bool isCorrect = CheckAnswer(q, answerStr);
            state.SubmitQuestion(isCorrect);
            if (isCorrect)
            {
                Console.WriteLine("Correct!");
            }
            else
            {
                Console.WriteLine("Wrong!");
            }

            Console.WriteLine($"Score so far: {state.GetCorrectAnswers()} / {state.GetTotalQuestions()}");
        }
    }

    static bool CheckAnswer(Question q, string answer)
    {
        switch (answer.ToUpper())
        {
            case "A":
                return q.Options[0] == q.Answer;
            case "B":
                return q.Options[1] == q.Answer;
            case "C":
                return q.Options[2] == q.Answer;
            case "D":
                return q.Options[3] == q.Answer;
            default:
                Console.WriteLine("Please mark either A, B, C, or D.");
                return false;
        }
    }
}
