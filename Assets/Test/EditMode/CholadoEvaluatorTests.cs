using Game.Cholado;
using NUnit.Framework;

public class CholadoEvaluatorTests
{
    // ideal, elegido, resultado, puntos
    [TestCase(1, 1, 1, 2)]
    [TestCase(1, 1, 0, 1)]
    [TestCase(1, 1, 2, 1)]
    [TestCase(0, 0, 2, 0)]
    [TestCase(2, 2, 0, 0)]
    [TestCase(2, 0, 2, 1)]
    [TestCase(2, 0, 1, 0)]
    [TestCase(0, 1, 1, 0)]
    public void Score_DependsOnSelectionAndResult(int ideal, int selected, int result, int expected)
    {
        var attempt = new IngredientAttempt(ideal, selected, result);

        Assert.That(CholadoEvaluator.Score(attempt), Is.EqualTo(expected));
    }

    // puntos de cada ingrediente -> satisfacción
    [TestCase(2, 2, 2, SatisfactionLevel.Perfect)]
    [TestCase(2, 2, 1, SatisfactionLevel.Perfect)]
    [TestCase(2, 2, 0, SatisfactionLevel.Ok)]
    [TestCase(1, 1, 1, SatisfactionLevel.Ok)]
    [TestCase(2, 0, 0, SatisfactionLevel.Bad)]
    [TestCase(0, 0, 0, SatisfactionLevel.Bad)]
    public void Evaluate_AppliesThresholds(int frio, int dulzor, int fruta, SatisfactionLevel expected)
    {
        var level = CholadoEvaluator.Evaluate(AttemptWorth(frio), AttemptWorth(dulzor), AttemptWorth(fruta));

        Assert.That(level, Is.EqualTo(expected));
    }

    [TestCase(new[] { 2, 2 }, SatisfactionLevel.Perfect)]
    [TestCase(new[] { 2, 0 }, SatisfactionLevel.Ok)]
    [TestCase(new[] { 1, 0 }, SatisfactionLevel.Bad)]
    [TestCase(new[] { 2, 2, 2, 1 }, SatisfactionLevel.Perfect)]
    [TestCase(new[] { 2, 2, 2, 0 }, SatisfactionLevel.Ok)]
    [TestCase(new[] { 1, 1, 1, 0 }, SatisfactionLevel.Bad)]
    public void Evaluate_ScalesWithRecipeSize(int[] points, SatisfactionLevel expected)
    {
        var attempts = System.Array.ConvertAll(points, AttemptWorth);

        Assert.That(CholadoEvaluator.Evaluate(attempts), Is.EqualTo(expected));
    }

    static IngredientAttempt AttemptWorth(int points) =>
        new IngredientAttempt(ideal: 1, selected: points == 0 ? 0 : 1, result: points == 2 ? 1 : 0);
}
