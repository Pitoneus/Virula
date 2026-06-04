using System;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public static CharacterStats Instance { get; private set; }

    [SerializeField] private CharacterSwitcher _characterSwitcher;
    private string _name;
    private int _maxHealth;
    private int[] _currentHealth = new int[2];
    private bool[] _isAlive = new bool[2];
    private int _characterIndex;

    public event Action<float> HealthChanged;
    //public event Action<float> EnergyChanged;

    public void Initialize()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void TakeDamage(int amount)
    {
        if (_isAlive[_characterIndex])
        {
            _currentHealth[_characterIndex] -= Mathf.Min(amount, _currentHealth[_characterIndex]);
            HealthChanged?.Invoke((float)_currentHealth[_characterIndex] / _maxHealth);
            ChexkDeath();
        }
    }

    private void ChexkDeath()
    {
        if (_currentHealth[_characterIndex] == 0)
        {
            _isAlive[_characterIndex] = false;
            if (!_characterSwitcher.SwichCharacter())
            {
                GameInput.Instance.SwitchInput(false);
                Debug.Log("All characters are dead");
            }
        }
    }

    public void RestoreHealth(int amount)
    {
        if (_isAlive[_characterIndex])
        {
            _currentHealth[_characterIndex] += Mathf.Min(amount, _maxHealth - _currentHealth[_characterIndex]);
        }
    }

    public void InitializeParameters(CharacterData[] character)
    {
        for (int i = 0; i < _currentHealth.Length; i++)
        {
            if (character[i] != null)
            {
                _currentHealth[i] = character[i].GetMaxHealth();
                _isAlive[i] = true;
            }
        }

        UpdateParameters(character[0], 0);
    }

    public void UpdateParameters(CharacterData character, int characterIndex)
    {
        _characterIndex = characterIndex;
        _name = character.GetName();
        _maxHealth = character.GetMaxHealth();
        HealthChanged?.Invoke((float)_currentHealth[_characterIndex] / _maxHealth);
    }

    public bool IsAlive(int characterIndex)
    {
        return _isAlive[characterIndex];
    }
}
