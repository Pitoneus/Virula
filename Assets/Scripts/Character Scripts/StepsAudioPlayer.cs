using UnityEngine;

public class StepsAudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource _legsAudioSource;
    [SerializeField] private AudioClip _stepSound;

    public void PlayStepSound()
    {
        if (!_legsAudioSource.isPlaying)
        {
            _legsAudioSource.PlayOneShot(_stepSound);
        }
        else
        {
            _legsAudioSource.Stop();
            _legsAudioSource.PlayOneShot(_stepSound);
        }
    }
}
