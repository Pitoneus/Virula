using UnityEngine;

public class CharacterSwitcher : MonoBehaviour
{
    [SerializeField] private CharacterStats _characterStats;
    [SerializeField] private CharacterMovement _characterMovement;
    [SerializeField] private CharacterCombatController _characterCombatController;
    [SerializeField] private CharacterVisual _characterVisual;

    [SerializeField] private CharacterData[] _characters = new CharacterData[2];
    private CharacterData _currentCharacter;
    private int _characterIndex;

    public void Initialize()
    {
        if (GameInput.Instance != null)
        {
            GameInput.Instance.OnSwitchCharacterPerformed += Player_OnSwitchCharacterPerformed;
        }
        else
        {
            Debug.LogError("GameInput.Instance is not initialized!");
        }

        _characterIndex = 0;
        _currentCharacter = _characters[_characterIndex];
        _characterStats.InitializeParameters(_characters);
        _characterMovement.UpdateParameters(_currentCharacter);
        _characterCombatController.InitializeParameters(_characters);
        _characterVisual.UpdateParameters(_currentCharacter);
    }

    private void Player_OnSwitchCharacterPerformed(object sender, System.EventArgs e)
    {
        SwichCharacter();
    }

    public bool SwichCharacter()
    {
        int newCharacterIndex = (_characterIndex + 1) % _characters.Length;
        Debug.Log("Next character index = " + newCharacterIndex);
        if (_characters[newCharacterIndex] != null)
        {
            Debug.Log("Next character is alive = " + _characterStats.IsAlive(newCharacterIndex));
            if (_characterStats.IsAlive(newCharacterIndex))
            {
                _characterIndex = newCharacterIndex;
                _currentCharacter = _characters[_characterIndex];
                UpdateCharacter();

                return true;
            }
            else
            {
                Debug.Log("Next character is dead");
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    private void UpdateCharacter()
    {
        _characterStats.UpdateParameters(_currentCharacter, _characterIndex);
        _characterMovement.UpdateParameters(_currentCharacter);
        _characterCombatController.UpdateParameters(_characterIndex);
        _characterVisual.UpdateParameters(_currentCharacter);
    }
}
