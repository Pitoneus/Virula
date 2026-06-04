using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Explosion : MonoBehaviour
{
    [SerializeField] private float damageRadius = 5f; // Радиус урона от взрыва
    [SerializeField] private float lightRadius = 10f; // Радиус света от взрыва
    [SerializeField] private int damage = 10; // Урон от взрыва
    [SerializeField] private Light2D explosionLight; // Свет от взрыва
    [SerializeField] private float lightDuration = 0.2f; // Длительность вспышки света
    [SerializeField] private float lightIntensity = 5f; // Интенсивность света
    [SerializeField] private float explosionInterval = 2f; // Интервал между взрывами
    [SerializeField] private ExplosionEffect explosionEffect;

    private float lightTimer;
    private AudioSource _audioSource;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        // Запускаем корутину для зацикленного взрыва
        StartCoroutine(LoopExplosion());
    }

    IEnumerator LoopExplosion()
    {
        while (true) // Бесконечный цикл
        {
            _audioSource.Play();
            explosionEffect.PlayAllParticleSystems();

            // Инициализация света
            if (explosionLight != null)
            {
                explosionLight.intensity = lightIntensity;
                explosionLight.pointLightOuterRadius = lightRadius; // Используем lightRadius для света
                explosionLight.enabled = true;
                lightTimer = lightDuration;
            }

            // Находим все объекты в радиусе урона
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, damageRadius);

            foreach (var hitCollider in hitColliders)
            {
                EnemyEntity enemy = hitCollider.GetComponent<EnemyEntity>();
                CharacterStats character = hitCollider.GetComponent<CharacterStats>();
                if (enemy != null)
                {
                    if (!IsWallBetween(transform.position, hitCollider.transform.position))
                    {
                        enemy.TakeDamage(damage);
                    }
                }
                else if (character != null)
                {
                    if (!IsWallBetween(transform.position, hitCollider.transform.position))
                    {
                        character.TakeDamage(damage);
                    }
                }
            }

            // Ждем завершения анимации света
            yield return new WaitForSeconds(lightDuration);

            // Отключаем свет
            if (explosionLight != null)
            {
                explosionLight.enabled = false;
            }

            // Ждем указанный интервал перед следующим взрывом
            yield return new WaitForSeconds(explosionInterval);
        }
    }

    private bool IsWallBetween(Vector2 start, Vector2 end)
    {
        RaycastHit2D hit = Physics2D.Linecast(start, end, LayerMask.GetMask("Walls"));
        return hit.collider != null;
    }
}