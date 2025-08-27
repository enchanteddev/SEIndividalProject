using System.Runtime.Intrinsics.Arm;
using AppState;

namespace QuestionGenerator;

public enum Operator { ADD, SUB, MUL, DIV };


public static class RandomHelper
{
    public static void Shuffle<T>(T[] array)
    {
        Random rng = AppStateSingleton.GetInstance().Rng;
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);          // 0 ≤ j ≤ i
            (array[i], array[j]) = (array[j], array[i]); // C# tuple swap
        }
    }
}

public class Question
{
    public int Operand1 { get; }
    public int Operand2 { get; }
    public Operator Op { get; }

    public int Answer { get; }

    public double[] Options { get; } = new double[4];

    public Question(int op1, int op2, Operator op)
    {
        Operand1 = op1;
        Operand2 = op2;
        Op = op;
        switch (op)
        {
            case Operator.ADD:
                Answer = op1 + op2;
                break;
            case Operator.SUB:
                Answer = op1 - op2;
                break;
            case Operator.MUL:
                Answer = op1 * op2;
                break;
            case Operator.DIV:
                Answer = op1 / op2;
                break;
        }

        Random rng = AppStateSingleton.GetInstance().Rng;
        for (int i = 0; i < 3; i++)
        {
            int diff = int.Max(Answer / 20, 5);
            int offset = rng.Next(-diff, diff);
            int newAnswer = offset + Answer;
            Options[i] = newAnswer;

        }
        Options[3] = Answer;
        RandomHelper.Shuffle(Options);
    }
}
public class QGenerator
{
    private readonly AppStateSingleton _state = AppStateSingleton.GetInstance();

    public Question GetNewQuestion()
    {
        bool canAskHard = _state.CanAskHardQuestions();
        Random rng = _state.Rng;
        int op1, op2;
        if (canAskHard)
        {
            op1 = rng.Next(0, 100);
            op2 = rng.Next(0, 100);
        }
        else
        {
            op1 = rng.Next(0, 20) * 5;
            op2 = rng.Next(0, 20) * 5;
        }
        Operator op = Operator.ADD;
        switch (rng.Next(0, 4))
        {
            case 0:
                op = Operator.ADD; break;
            case 1:
                op = Operator.MUL; break;
            case 2:
                op = Operator.DIV; break;
            case 3:
                op = Operator.SUB; break;
        }

        return new Question(op1, op2, op);
    }
}
