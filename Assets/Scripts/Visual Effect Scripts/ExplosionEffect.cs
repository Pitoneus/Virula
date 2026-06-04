using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    private ParticleSystem[] particleSystems;

    private void Start()
    {
        particleSystems = GetComponentsInChildren<ParticleSystem>();
    }

    public void PlayAllParticleSystems()
    {
        foreach (var particleSystem in particleSystems)
        {
            particleSystem.Play();
        }
    }
}
