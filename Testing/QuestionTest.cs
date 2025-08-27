using QuestionGenerator;

namespace Testing;

[TestClass]
public class QuestionTest
{
    [TestMethod]
    public void CheckCorrectOptionExists()
    {
        QGenerator generator = new QGenerator();
        Question q = generator.GetNewQuestion();
        int expectedAnswer = 0;
        switch (q.Op)
        {
            case Operator.ADD:
                expectedAnswer = q.Operand1 + q.Operand2; break;
            case Operator.SUB:
                expectedAnswer = q.Operand1 - q.Operand2; break;
            case Operator.DIV:
                expectedAnswer = q.Operand1 / q.Operand2; break;
            case Operator.MUL:
                expectedAnswer = q.Operand1 * q.Operand2; break;
        }
        Assert.AreEqual(expectedAnswer, q.Answer);
    }
}
