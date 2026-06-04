using UnityEngine;

public class EnemyAttackTriggerActivator : MonoBehaviour
{
    [SerializeField] private CapsuleCollider2D _attackTrigger;

    public void AttackColliderTurnOff()
    {
        _attackTrigger.enabled = false;
    }

    public void AttackColliderTurnOn()
    {
        _attackTrigger.enabled = true;
    }
}
