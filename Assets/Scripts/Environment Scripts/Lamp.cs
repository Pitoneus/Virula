using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lamp : DestructibleObject
{
    [SerializeField] private Sprite _brokenLampSprite;
    [SerializeField] private Light2D _light2D;
    [SerializeField] private ParticleSystem _sparkParticles;
    [SerializeField] private ParticleSystem _smokeParticles;

    private SpriteRenderer _spriteRenderer;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void DestroyObject(Bullet bullet)
    {
        _spriteRenderer.sprite = _brokenLampSprite;
        _light2D.enabled = false;
        _sparkParticles.Play();
        _smokeParticles.Play();
    }
}
