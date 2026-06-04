using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    public void PlayMovingAnimation(float speed)
    {
        _animator.speed = speed;
        _animator.SetBool("IsMoving", true);
    }

    public void StopMovingAnimation()
    {
        _animator.speed = 1;
        _animator.SetBool("IsMoving", false);
    }

    public void PlayAttackAnimation()
    {
        _animator.SetTrigger("Attack");
    }
}
