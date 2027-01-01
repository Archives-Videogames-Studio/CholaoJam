using UnityEngine;

namespace Game.Minigames
{
    public enum NivelSeleccion
    {
        Bajo = 0,
        Medio = 1,
        Alto = 2
    }

    public enum FeedbackType
    {
        Chimba,
        Melo,
        Paila
    }

    /// <summary>
    /// Reglas compartidas por los minijuegos de ingrediente.
    /// </summary>
    public static class MinigameRules
    {
        /// <summary>Convierte un valor de 0 a 1 en un nivel.</summary>
        public static int LevelFromValue(float value)
        {
            float v = Mathf.Clamp01(value);

            if (v < 0.33f) return 0;
            return v < 0.66f ? 1 : 2;
        }

        /// <summary>
        /// Con Medio nunca sale Paila; con Bajo o Alto sale si se cae en el extremo opuesto.
        /// </summary>
        public static FeedbackType Feedback(int selected, int result)
        {
            if (selected == result) return FeedbackType.Chimba;
            return Mathf.Abs(selected - result) == 1 ? FeedbackType.Melo : FeedbackType.Paila;
        }

        public static string FeedbackText(FeedbackType type)
        {
            switch (type)
            {
                case FeedbackType.Chimba: return "¡Chimba!";
                case FeedbackType.Paila:  return "Paila!";
                default:                  return "Melo!";
            }
        }
    }
}
