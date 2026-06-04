using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovement : MonoBehaviour
{
    public static CharacterMovement Instance { get; private set; }

    [SerializeField] private GameObject _legs;
    [SerializeField] private float _legsRotationSpeed = 10;

    private float _walkingSpeed;
    private float _dashForce;
    private float _dashDuration;
    private float _dashCooldown;
    private float _rotationSpeed;

    private Rigidbody2D _rigidbody;
    private CharacterVisual _characterVisual;
    private Vector2 _movementVector;
    private float _currentSpeed;

    private bool _isDashing = false;
    private float _dashTimer = 0f;
    private float _cooldownTimer = 0f;

    public void Initialize()
    {
        if (Instance == null)
        {
            if (GameInput.Instance != null)
            {
                GameInput.Instance.OnDashPerformed += Player_OnDashPerformed;
            }
            Instance = this;
            _rigidbody = GetComponent<Rigidbody2D>();
            _characterVisual = GetComponent<CharacterVisual>();
        }
    }

    private void OnDisable()
    {
        GameInput.Instance.OnDashPerformed -= Player_OnDashPerformed;
    }

    private void Player_OnDashPerformed(object sender, System.EventArgs e)
    {
        Debug.Log("Dash activated");
        if (!_isDashing && _cooldownTimer <= 0f)
        {
            StartDash();
        }
    }

    private void StartDash()
    {
        _isDashing = true;
        _dashTimer = _dashDuration;
        _cooldownTimer = _dashCooldown;

        if (_movementVector.magnitude > 0)
        {
            _rigidbody.linearVelocity = _movementVector.normalized * _dashForce;
            Debug.Log(_rigidbody.linearVelocity);
        }
        else
        {
            Vector2 dashDirection = (GameInput.Instance.GetMouseWorldPosition() - _rigidbody.position).normalized;
            _rigidbody.linearVelocity = dashDirection * _dashForce;
        }
    }

    private void EndDash()
    {
        _isDashing = false;
        _rigidbody.linearVelocity = Vector2.zero;
    }

    private void DashTimerCheck()
    {
        if (_isDashing)
        {
            _dashTimer -= Time.deltaTime;
            if (_dashTimer <= 0f)
            {
                EndDash();
            }
        }

        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
        }
    }

    private void Update()
    {
        DashTimerCheck();
        SpeedHandler();
        _movementVector = GameInput.Instance.GetMovementVector();
        UpdateCharacterMovingAnimation();
        RotateTowardsMousePosition();
        RotateLegs();
    }

    private void FixedUpdate()
    {
        if (!_isDashing)
        {
            Movement();
        }
    }

    private void SpeedHandler()
    {
        _currentSpeed = _walkingSpeed;
    }

    private void Movement()
    {
        _rigidbody.linearVelocity = _movementVector * _currentSpeed;
    }

    private void UpdateCharacterMovingAnimation()
    {
        if (_movementVector.magnitude > 0)
        {
            _characterVisual.StartLegsMovingAnimation(_currentSpeed / _walkingSpeed);
        }
        else
        {
            _characterVisual.StopLegsMovingAnimation();
        }
    }

    private void RotateTowardsMousePosition()
    {
        Vector2 mousePos = GameInput.Instance.GetMouseWorldPosition();
        Vector2 playerPos = _rigidbody.position;
        Vector2 lookDir = mousePos - playerPos;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }

    private void RotateLegs()
    {
        if (_movementVector.magnitude > 0)
        {
            float angle = Mathf.Atan2(_movementVector.y, _movementVector.x) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
            _legs.transform.rotation = Quaternion.Lerp(_legs.gameObject.transform.rotation, targetRotation, _legsRotationSpeed * Time.deltaTime);
        }
    }

    public void UpdateParameters(CharacterData character)
    {
        _walkingSpeed = character.GetWalkingSpeed();
        _dashForce = character.GetDashForce();
        _dashDuration = character.GetDashDuration();
        _dashCooldown = character.GetDashCooldown();
        _rotationSpeed = character.GetRotationSpeed();
    }
}
