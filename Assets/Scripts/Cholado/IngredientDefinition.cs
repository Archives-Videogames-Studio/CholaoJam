using UnityEngine;

namespace Game.Cholado
{
    /// <summary>
    /// Un ingrediente del cholado. Para añadir uno nuevo se crea un asset,
    /// su escena de minijuego y sus sprites.
    /// </summary>
    [CreateAssetMenu(menuName = "Cholao/Ingredient", fileName = "Ingredient")]
    public class IngredientDefinition : ScriptableObject
    {
        [Tooltip("Nombre que ve el jugador en los avisos.")]
        public string displayName;

        [Tooltip("Escena del minijuego (debe estar en Build Settings).")]
        public string minigameScene;

        [Tooltip("Ingrediente que hay que echar antes. Vacío si no necesita ninguno.")]
        public IngredientDefinition requires;
    }
}
