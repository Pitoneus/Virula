using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterStatsUI : MonoBehaviour
{
    [SerializeField] private Image _healthBar;
    //[SerializeField] private Image _ennergyBar;
    [SerializeField] private TextMeshProUGUI _ammoCountText;

    private int _currentAmmunitionCount = 0;
    private int _currentMagazineCapacity = 0;

    public void Initialize()
    {
        CharacterStats.Instance.HealthChanged += Character_HealthChanged;
        CharacterCombatController.Instance.CurrentMagazineCapacityChanged += Character_CurrentMagazineCapacityChanged;
        CharacterCombatController.Instance.CurrentAmmunitionChanged += Character_CurrentAmmunitionChanged;

        _healthBar.fillAmount = 1;
        //_ennergyBar.fillAmount = 1;
    }

    private void Character_CurrentAmmunitionChanged(int value)
    {
        _currentAmmunitionCount = value;
        _ammoCountText.text = "Ammo: " + _currentMagazineCapacity + "/" + _currentAmmunitionCount;
    }

    private void Character_CurrentMagazineCapacityChanged(int value)
    {
        _currentMagazineCapacity = value;
        _ammoCountText.text = "Ammo: " + _currentMagazineCapacity + "/" + _currentAmmunitionCount;
    }

    private void Character_HealthChanged(float value)
    {
        _healthBar.fillAmount = value;
    }
}
