using UnityEngine;

public class CharacterVisual : MonoBehaviour
{
    public static CharacterVisual Instance { get; private set; }

    [SerializeField] private SpriteRenderer _bodySpriteRenderer;
    [SerializeField] private Animator _bodyAnimatorController;
    [SerializeField] private SpriteRenderer _legsSpriteRenderer;
    [SerializeField] private Animator _legsAnimatorController;

    public void Initialize()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void UpdateParameters(CharacterData character)
    {
        _bodySpriteRenderer.sprite = character.GetBodySprite();
        _bodyAnimatorController.runtimeAnimatorController = character.GetBodyAnimatorController();
        _legsSpriteRenderer.sprite = character.GetLegsSprite();
        _legsAnimatorController.runtimeAnimatorController = character.GetLegsAnimatorController();
    }

    public void StartLegsMovingAnimation(float speedMultiplier)
    {
        _legsAnimatorController.SetBool("IsMoving", true);
        _legsAnimatorController.speed = speedMultiplier;
    }

    public void StopLegsMovingAnimation()
    {
        _legsAnimatorController.SetBool("IsMoving", false);
        _legsAnimatorController.speed = 1;
    }

    public void StartShootingAnimation()
    {
        _bodyAnimatorController.SetTrigger("Shoot");
    }

    public void StartReloadingAnimation()
    {
        _bodyAnimatorController.SetTrigger("Reload");
    }
}
