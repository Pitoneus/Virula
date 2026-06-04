using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TestShotEffect : MonoBehaviour, IShotEffect
{
    [SerializeField] private Light2D _shootingFlash;
    [SerializeField] private float _shootingFlashDuration;

    public void PlayShootingEffect()
    {
        StartCoroutine(ShootingFlash());
    }

    private IEnumerator ShootingFlash()
    {
        _shootingFlash.enabled = true;
        yield return new WaitForSeconds(0.06f);
        _shootingFlash.enabled = false;
    }
}
