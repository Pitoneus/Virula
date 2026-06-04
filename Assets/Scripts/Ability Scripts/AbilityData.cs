using UnityEngine;

[CreateAssetMenu(fileName = "NewAbilityData", menuName = "Characters/AbilityData")]
public class AbilityData : ScriptableObject
{
    [SerializeField] private int _energyCount;

    [SerializeField] private string _firstAbilityName;
    [SerializeField] private int _firstAbilityEnergyCost;
    [SerializeField] private float _firstAbilityCooldown;
    [SerializeField] private IAbility _firstAbilityObject;

    [SerializeField] private string _secondAbilityName;
    [SerializeField] private int _secondAbilityEnergyCost;
    [SerializeField] private float _secondAbilityCooldown;
    [SerializeField] private IAbility _secondAbilityObject;

    public int GetEnergyCount() => _energyCount;
}
