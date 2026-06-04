using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterData", menuName = "Characters/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Base Characteristics")]
    [SerializeField] private string _name;
    [SerializeField] private int _maxHealth;
    [SerializeField] private float _walkingSpeed;
    [SerializeField] private float _dashForce;
    [SerializeField] private float _dashDuration;
    [SerializeField] private float _dashCooldown;
    [SerializeField] private float _rotationSpeed;

    [Header("Combat")]
    [SerializeField] private CombatData _combatData;

    [Header("Abilities")]
    [SerializeField] private AbilityData _abilityData;

    [Header("Visual")]
    [SerializeField] private Sprite _bodySprite;
    [SerializeField] private RuntimeAnimatorController _bodyAnimatorController;
    [SerializeField] private Sprite _legsSprite;
    [SerializeField] private RuntimeAnimatorController _legsAnimatorController;

    public string GetName() => _name;
    public int GetMaxHealth() => _maxHealth;
    public float GetWalkingSpeed() => _walkingSpeed;
    public float GetDashForce() => _dashForce;
    public float GetDashDuration() => _dashDuration;
    public float GetDashCooldown() => _dashCooldown;
    public float GetRotationSpeed() => _rotationSpeed;

    public CombatData GetCombatData() => _combatData;

    public Sprite GetBodySprite() => _bodySprite;
    public RuntimeAnimatorController GetBodyAnimatorController() => _bodyAnimatorController;
    public Sprite GetLegsSprite() => _legsSprite;
    public RuntimeAnimatorController GetLegsAnimatorController() => _legsAnimatorController;
}
