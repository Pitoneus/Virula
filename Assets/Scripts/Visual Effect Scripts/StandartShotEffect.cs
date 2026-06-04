using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class StandartShotEffect : MonoBehaviour, IShotEffect
{
    [SerializeField] private Light2D _shootingFlash;
    [SerializeField] private float _shootingFlashDuration;
    [SerializeField] ParticleSystem _smokeEffect;
    [SerializeField] private Light2D _muzzleflashLight;
    [SerializeField] private Animator _muzzleflashAnimator;

    private void Start()
    {
        _muzzleflashAnimator.speed = 0;
    }

    public void PlayShootingEffect()
    {
        SpawnSmoke();
        StartCoroutine(ShootingFlash());
        StartCoroutine(PlayMuzzleflashAnimation());
    }

    private IEnumerator ShootingFlash()
    {
        _shootingFlash.enabled = true;
        yield return new WaitForSeconds(0.06f);
        _shootingFlash.enabled = false;
    }

    private IEnumerator PlayMuzzleflashAnimation()
    {
        _muzzleflashLight.enabled = true;
        _muzzleflashAnimator.speed = 1;
        _muzzleflashAnimator.Play(_muzzleflashAnimator.GetCurrentAnimatorStateInfo(0).fullPathHash);
        yield return new WaitForSeconds(0.06f);
        _muzzleflashAnimator.speed = 0;
        _muzzleflashLight.enabled = false;
    }

    private void SpawnSmoke()
    {
        Vector2 targetPosition = transform.position + transform.up * 1.05f;
        ParticleSystem smoke = Instantiate(_smokeEffect, targetPosition, Quaternion.identity);
        smoke.Play();
    }
}
