using System;

namespace Game.Cholado
{
    public enum SatisfactionLevel
    {
        Bad,
        Ok,
        Perfect
    }

    /// <summary>
    /// Lo que pasó con un ingrediente (0=Bajo, 1=Medio, 2=Alto).
    /// </summary>
    public readonly struct IngredientAttempt
    {
        public IngredientAttempt(int ideal, int selected, int result)
        {
            Ideal = ideal;
            Selected = selected;
            Result = result;
        }

        public int Ideal { get; }
        public int Selected { get; }
        public int Result { get; }
    }

    /// <summary>
    /// Reglas de puntuación del cholado.
    /// </summary>
    public static class CholadoEvaluator
    {
        public static int Score(IngredientAttempt attempt)
        {
            if (attempt.Selected != attempt.Ideal)
                return attempt.Result == attempt.Ideal ? 1 : 0;

            int distance = Math.Abs(attempt.Result - attempt.Ideal);

            if (distance == 0) return 2;
            return distance == 1 ? 1 : 0;
        }

        /// <summary>
        /// Perfecto desde 5/6 del máximo y Ok desde la mitad, sin importar
        /// cuántos ingredientes tenga la receta (con tres: 5 y 3 puntos).
        /// </summary>
        public static SatisfactionLevel Evaluate(params IngredientAttempt[] attempts)
        {
            int total = 0;

            foreach (var attempt in attempts)
                total += Score(attempt);

            int max = attempts.Length * 2;

            if (total * 6 >= max * 5) return SatisfactionLevel.Perfect;
            return total * 2 >= max ? SatisfactionLevel.Ok : SatisfactionLevel.Bad;
        }
    }
}
