using UnityEngine;

[CreateAssetMenu(fileName = "CraftingDictionary", menuName = "Scriptable Objects/CraftingDictionary")]
public class CraftingDictionary : ScriptableObject
{
    [SerializeField] CraftingOption[] craftingOptions;
    public CraftingOption[] GetCraftingOptions => craftingOptions;
    public int optionCount => craftingOptions.Length; 
}
