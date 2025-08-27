using AppState;
using QuestionGenerator;

namespace Testing;

[TestClass]
public sealed class QGeneratorTest
{

    [TestMethod]
    public void DifficultyGenerationTest()
    {
        AppStateSingleton state = AppStateSingleton.GetInstanceReset();
        QGenerator generator = new QGenerator();
        state.SubmitQuestion(false);
        Question q = generator.GetNewQuestion();
        Assert.AreEqual(q.Operand1 % 5, 0);
        Assert.AreEqual(q.Operand2 % 5, 0);
    }
}
