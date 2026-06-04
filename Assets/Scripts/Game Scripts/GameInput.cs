using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    [SerializeField] private Camera _camera;

    private InputSystem_Actions _inputActions;
    private bool _isInputEnabled;

    //public event EventHandler OnSprintStarted;
    //public event EventHandler OnSprintCanceled;
    public event EventHandler OnDashPerformed;
    public event EventHandler OnInteractPerformed;
    public event EventHandler OnShootStarted;
    public event EventHandler OnShootCanceled;
    public event EventHandler OnShootPerformed;
    public event EventHandler OnShootAlternativeStarted;
    public event EventHandler OnShootAlternativeCanceled;
    public event EventHandler OnReloadPerformed;
    public event EventHandler OnSwitchCharacterPerformed;
    public event EventHandler OnFlashlightPerformed;
    public event EventHandler OnPausePerformed;

    public void Initialize()
    {
        if (Instance == null)
        {
            Instance = this;
            _inputActions = new InputSystem_Actions();
            _inputActions.Enable();
            _isInputEnabled = true;

            //_inputActions.Player.Sprint.started += OnSprint_started;
            //_inputActions.Player.Sprint.canceled += OnSprint_canceled;
            _inputActions.Player.Dash.performed += OnDash_performed;
            _inputActions.Player.Interact.performed += OnInteract_performed;
            _inputActions.Player.Shoot.started += OnShoot_started;
            _inputActions.Player.Shoot.canceled += OnShoot_canceled;
            _inputActions.Player.Shoot.performed += OnShoot_performed;
            _inputActions.Player.ShootAlternative.started += OnShootAlternative_started;
            _inputActions.Player.ShootAlternative.canceled += OnShootAlternative_canceled;
            _inputActions.Player.Reload.performed += OnReload_performed;
            _inputActions.Player.SwitchCharacter.performed += OnSwitchCharacter_performed;
            _inputActions.Player.Flashlight.performed += OnFlashlight_performed;
            _inputActions.Player.Pause.performed += OnPause_performed;

            Debug.Log("GameInput was initialized");
        }
    }

    private void OnDisable()
    {
        //_inputActions.Player.Sprint.started -= OnSprint_started;
        //_inputActions.Player.Sprint.canceled -= OnSprint_canceled;
        _inputActions.Player.Dash.performed -= OnDash_performed;
        _inputActions.Player.Interact.performed -= OnInteract_performed;
        _inputActions.Player.Shoot.started -= OnShoot_started;
        _inputActions.Player.Shoot.canceled -= OnShoot_canceled;
        _inputActions.Player.ShootAlternative.started -= OnShootAlternative_started;
        _inputActions.Player.ShootAlternative.canceled -= OnShootAlternative_canceled;
        _inputActions.Player.Reload.performed -= OnReload_performed;
        _inputActions.Player.SwitchCharacter.performed -= OnSwitchCharacter_performed;
        _inputActions.Player.Flashlight.performed -= OnFlashlight_performed;
        _inputActions.Player.Pause.performed -= OnPause_performed;
    }

    //private void OnSprint_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    //{
    //    OnSprintStarted?.Invoke(this, EventArgs.Empty);
    //}

    //private void OnSprint_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    //{
    //    OnSprintCanceled?.Invoke(this, EventArgs.Empty);
    //}

    private void OnDash_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnDashPerformed?.Invoke(this, EventArgs.Empty);
    }

    private void OnInteract_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractPerformed?.Invoke(this, EventArgs.Empty);
    }

    private void OnShoot_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnShootStarted?.Invoke(this, EventArgs.Empty);
    }

    private void OnShoot_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnShootCanceled?.Invoke(this, EventArgs.Empty);
    }

    private void OnShoot_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnShootPerformed?.Invoke(this, EventArgs.Empty);
    }

    private void OnShootAlternative_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnShootAlternativeStarted?.Invoke(this, EventArgs.Empty);
    }

    private void OnShootAlternative_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnShootAlternativeCanceled?.Invoke(this, EventArgs.Empty);
    }

    private void OnReload_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnReloadPerformed?.Invoke(this, EventArgs.Empty);
    }

    private void OnSwitchCharacter_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnSwitchCharacterPerformed?.Invoke(this, EventArgs.Empty);
    }

    private void OnFlashlight_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnFlashlightPerformed?.Invoke(this, EventArgs.Empty);
    }

    private void OnPause_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPausePerformed?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVector()
    {
        return _inputActions.Player.Move.ReadValue<Vector2>().normalized;
    }

    // TODO: Сделать ввод через Input System
    public Vector2 GetMouseWorldPosition()
    {
        if (_isInputEnabled)
        {
            return _camera.ScreenToWorldPoint(Input.mousePosition);
        }
        else
        {
            return Vector2.zero;
        }
    }

    public void SwitchInput(bool flag)
    {
        _isInputEnabled = flag;
        if (flag)
            _inputActions.Enable();
        else
            _inputActions.Disable();
    }
}
