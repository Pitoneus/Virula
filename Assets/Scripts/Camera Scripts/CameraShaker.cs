using DG.Tweening;
using UnityEngine;

public class CameraShaker : MonoBehaviour
{
    public void Shake(float shakeDuration, float shakeAmount)
    {
        transform.DOComplete();
        transform.DOShakePosition(shakeDuration, shakeAmount, 100);
    }
}
