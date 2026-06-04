using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private GameInput _gameInput;
    [SerializeField] private CharacterVisual _characterVisual;
    [SerializeField] private CharacterStats _characterStats;
    [SerializeField] private CharacterMovement _characterMovement;
    [SerializeField] private CharacterCombatController _characterCombatController;
    [SerializeField] private CharacterSwitcher _characterSwitcher;
    [SerializeField] private FlashlightController _flashController;

    [SerializeField] private CharacterStatsUI _characterStatsUI;

    private void Awake()
    {
        _gameInput.Initialize();
        _characterVisual.Initialize();
        _characterStats.Initialize();
        _characterMovement.Initialize();
        _characterCombatController.Initialize();
        _characterStatsUI.Initialize();
        _characterSwitcher.Initialize();
        _flashController.Initialize();

        //_characterStatsUI.Initialize();
    }
}
