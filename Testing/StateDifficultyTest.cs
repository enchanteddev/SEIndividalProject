using AppState;

namespace Testing;

[TestClass]
public class StateDifficultyTest
{
    [TestMethod]
    public void DifficultyTest75()
    {
        AppStateSingleton state = AppStateSingleton.GetInstanceReset();
        state.SubmitQuestion(true);
        state.SubmitQuestion(true);
        state.SubmitQuestion(true);
        state.SubmitQuestion(false);
        Console.WriteLine($"{state.GetTotalQuestions()}, {state.GetCorrectAnswers()}");
        Assert.AreEqual(state.CanAskHardQuestions(), true);
    }

    [TestMethod]
    public void DifficultyTest50()
    {
        AppStateSingleton state = AppStateSingleton.GetInstanceReset();
        state.SubmitQuestion(true);
        state.SubmitQuestion(true);
        state.SubmitQuestion(false);
        state.SubmitQuestion(false);
        Assert.AreEqual(state.CanAskHardQuestions(), false);
    }

    [TestMethod]
    public void DifficultyTest25()
    {
        AppStateSingleton state = AppStateSingleton.GetInstanceReset();
        state.SubmitQuestion(true);
        state.SubmitQuestion(false);
        state.SubmitQuestion(false);
        state.SubmitQuestion(false);
        Assert.AreEqual(state.CanAskHardQuestions(), false);
    }
}
