using System;
using System.Collections.Generic;
using Game.Cholado;
using UnityEngine;

namespace Game.Clients
{
    [Serializable]
    public struct RecipeEntry
    {
        public IngredientDefinition ingredient;

        [Tooltip("0=Bajo, 1=Medio, 2=Alto")]
        [Range(0, 2)] public int level;
    }

    [CreateAssetMenu(
        menuName = "Cholao/Client Profile",
        fileName = "ClientProfile")]
    public class ClientProfile : ScriptableObject
    {
        [Header("Info básica")]
        public string clientName;
        public Sprite portrait;
        [TextArea] public string shortDescription;

        [Header("Animator")]
        public AnimatorOverrideController animatorOverride;  // ← NUEVO

        [Header("Diálogos OIGA")]
        [TextArea] public string[] oigaLines;

        [Header("Pistas OIGA (palabras a resaltar)")]
        public string[] oigaKeywords;

        [Header("Cholado ideal")]
        public List<RecipeEntry> recipe = new List<RecipeEntry>();

        [Header("Reacción al cholado")]
        [TextArea] public string[] reactionPerfectLines; 
        [TextArea] public string[] reactionOkLines;
        [TextArea] public string[] reactionBadLines;

        [Header("Sprites de reacción")]
        public Sprite reactionChimba;
        public Sprite reactionMelo;
        public Sprite reactionPaila;

        [Header("Parámetros de movimiento")]
        public float moveSpeed = 2f;

        /// <summary>Nivel que pide el cliente; Medio si el ingrediente no está en su receta.</summary>
        public int IdealLevel(IngredientDefinition ingredient)
        {
            foreach (var entry in recipe)
                if (entry.ingredient == ingredient) return entry.level;

            return 1;
        }
    }
}
