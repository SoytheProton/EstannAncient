using MegaCrit.Sts2.Core.Models;

namespace EstannAncient.EstannAncientCode.CrossModCompatability;

public static class CustomEstannRelicsExtension
{
    internal static readonly Dictionary<ModelId, ModelId> CustomEstannRelics = [];
    
    /// <summary>
    /// Call this extension in your card constructor (with an Interop for an optional dependency), along with the character ModelId to add a custom Experimental Card.
    /// </summary>
    public static void AddExperimentalCardForCustomCharacters(this RelicModel relicModel, CharacterModel characterModel)
    {
        if (CustomEstannRelics.ContainsKey(relicModel.Id))
        {
            EstannAncientMainFile.Logger.Warn($"Relic {relicModel.Id} attempted to add be added multiple times to Estann Relics list.");
        }
        CustomEstannRelics[relicModel.Id] = characterModel.Id;
    }
}