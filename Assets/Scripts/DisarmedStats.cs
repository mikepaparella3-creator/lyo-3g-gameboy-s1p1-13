using UnityEngine;

[CreateAssetMenu(fileName = "DisarmedStats", menuName = "Scriptable Objects/DisarmedStats")]
public class DisarmedStats : ScriptableObject
{
    [SerializeField] int damage;
    [SerializeField] float attackRate;
    [SerializeField] RuntimeAnimatorController animatorController;

    public int Damage => damage;
    public float AttackRate => attackRate;
    public RuntimeAnimatorController AnimatorController => animatorController;
}
