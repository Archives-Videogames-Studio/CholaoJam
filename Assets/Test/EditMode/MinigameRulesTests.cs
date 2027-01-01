using Game.Minigames;
using NUnit.Framework;

public class MinigameRulesTests
{
    [TestCase(0, 0, FeedbackType.Chimba)]
    [TestCase(0, 1, FeedbackType.Melo)]
    [TestCase(0, 2, FeedbackType.Paila)]
    [TestCase(1, 0, FeedbackType.Melo)]
    [TestCase(1, 1, FeedbackType.Chimba)]
    [TestCase(1, 2, FeedbackType.Melo)]
    [TestCase(2, 0, FeedbackType.Paila)]
    [TestCase(2, 1, FeedbackType.Melo)]
    [TestCase(2, 2, FeedbackType.Chimba)]
    public void Feedback_ComparesSelectionWithResult(int selected, int result, FeedbackType expected)
    {
        Assert.That(MinigameRules.Feedback(selected, result), Is.EqualTo(expected));
    }

    [TestCase(-1f, 0)]
    [TestCase(0.32f, 0)]
    [TestCase(0.33f, 1)]
    [TestCase(0.65f, 1)]
    [TestCase(0.66f, 2)]
    [TestCase(2f, 2)]
    public void LevelFromValue_SplitsInThirds(float value, int expected)
    {
        Assert.That(MinigameRules.LevelFromValue(value), Is.EqualTo(expected));
    }
}
