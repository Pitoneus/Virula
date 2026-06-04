using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private State _startingState;
    [SerializeField] private float _roamingDistanceMax = 7f;
    [SerializeField] private float _roamingDistanceMin = 3f;
    [SerializeField] private float _roamingTimerMax = 2f;

    [SerializeField] private bool _isChasingEnemy = false;
    [SerializeField] private float _chasingDistance = 4f;
    [SerializeField] private float _chasingSpeedMultiplier = 2f;

    [SerializeField] private bool _isAttackingEnemy = false;
    [SerializeField] private float _attackingDistance = 2f;
    [SerializeField] private float _attackRate = 2f;

    [SerializeField] public bool isActive = true;

    private float _nextAttackTime = 0f;

    private NavMeshAgent _navMeshAgent;
    private State _currentState;
    private float _roamingTimer;
    private Vector3 _roamingPosition;
    private Vector3 _startingPosition;

    private float _roamingSpeed;
    private float _chasingSpeed;

    [SerializeField] private EnemyVisual _enemyVisual;

    private enum State
    {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        Dying
    }

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;
        _currentState = _startingState;

        _roamingSpeed = _navMeshAgent.speed;
        _chasingSpeed = _navMeshAgent.speed * _chasingSpeedMultiplier;
    }

    private void Update()
    {
        if (isActive)
        {
            StateHandler();
            ChangeFacingDirection();
        }
    }

    private void StateHandler()
    {
        switch (_currentState)
        {
            case State.Roaming:
                _roamingTimer -= Time.deltaTime;
                if (_roamingTimer < 0)
                {
                    Roaming();
                    _roamingTimer = _roamingTimerMax;
                }
                CheckCurrentState();
                break;
            case State.Chasing:
                ChasingTarget();
                CheckCurrentState();
                break;
            case State.Attacking:
                AttackingTarget();
                CheckCurrentState();
                break;
            case State.Dying:
                break;
            default:
            case State.Idle:
                break;
        }
    }

    private void ChasingTarget()
    {
        _navMeshAgent.SetDestination(CharacterMovement.Instance.transform.position);
        _enemyVisual.PlayMovingAnimation(1.5f);
    }

    private void CheckCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, CharacterMovement.Instance.transform.position);
        State newState = State.Roaming;

        if (_isChasingEnemy)
        {
            if (distanceToPlayer <= _chasingDistance)
            {
                newState = State.Chasing;
            }
        }

        if (_isAttackingEnemy)
        {
            if (distanceToPlayer <= _attackingDistance)
            {
                newState = State.Attacking;
            }
        }

        if (newState != _currentState)
        {
            if (newState == State.Chasing)
            {
                _navMeshAgent.ResetPath();
                _navMeshAgent.speed = _chasingSpeed;
                _enemyVisual.PlayMovingAnimation(1.5f);
            }
            else if (newState == State.Roaming)
            {
                _roamingTimer = 0f;
                _navMeshAgent.speed = _roamingSpeed;
                _enemyVisual.PlayMovingAnimation(1);
            }
            else if (newState == State.Attacking)
            {
                _navMeshAgent.ResetPath();
                _enemyVisual.StopMovingAnimation();
            }
            else if (newState == State.Idle)
            {
                _enemyVisual.StopMovingAnimation();
            }

            _currentState = newState;
        }
    }

    private void AttackingTarget()
    {
        if (Time.time > _nextAttackTime)
        {
            _enemyVisual.PlayAttackAnimation();
            _nextAttackTime = Time.time + _attackRate;
        }
    }

    public bool IsWalking()
    {
        if (_navMeshAgent.velocity == Vector3.zero)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public bool IsChasing()
    {
        if (_navMeshAgent.speed == _chasingSpeed)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void Roaming()
    {
        _startingPosition = transform.position;
        _roamingPosition = GetRoamingPosition();
        _navMeshAgent.SetDestination(_roamingPosition);
        _enemyVisual.PlayMovingAnimation(1f);
    }

    private Vector3 GetRoamingPosition()
    {
        Vector3 randomDirection = GetRandomDirection() * Random.Range(_roamingDistanceMin, _roamingDistanceMax);
        Vector3 tentativePosition = _startingPosition + randomDirection;

        NavMeshHit navMeshHit;
        if (NavMesh.SamplePosition(tentativePosition, out navMeshHit, _roamingDistanceMax, NavMesh.AllAreas))
        {
            return navMeshHit.position;
        }

        return _startingPosition;
    }

    private Vector3 GetRandomDirection()
    {
        return new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
    }

    private void ChangeFacingDirection()
    {
        Vector3 directionToPlayer = CharacterMovement.Instance.transform.position - transform.position;

        if (_currentState == State.Attacking)
        {
            float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
        }
        else
        {
            Vector3 velocity = _navMeshAgent.velocity;
            if (velocity.sqrMagnitude > 0.01f)
            {
                float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
            }
        }
    }

    public void StopEnemy()
    {
        isActive = false;
        _navMeshAgent.isStopped = true;
        _navMeshAgent.ResetPath();
        _enemyVisual.StopMovingAnimation();
    }
}
