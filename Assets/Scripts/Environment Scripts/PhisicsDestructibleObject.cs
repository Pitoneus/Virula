using System.Collections;
using UnityEngine;

public class PhisicsDestructibleObject : DestructibleObject
{
    [SerializeField] private GameObject[] _fragments;
    [SerializeField] private float _destroyDelay;
    [SerializeField] private float _slowdownDuration;
    [SerializeField] private float _firstForceMultiplier;
    [SerializeField] private float _secondForceMultiplier;
    [SerializeField] private float _spreadAngle;
    [SerializeField] private ParticleSystem _smokeParticles;
    [SerializeField] private ParticleSystem _fragmentParticles;
    [SerializeField] private Vector2 _sizeRange = new Vector2(0f, 0f);

    protected override void DestroyObject(Bullet bullet)
    {
        float playerRotationAngle = CharacterMovement.Instance.transform.eulerAngles.z;

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        foreach (var fragment in _fragments)
        {
            if (fragment != null)
            {
                float randomSize = Random.Range(_sizeRange.x, _sizeRange.y);
                fragment.transform.localScale = new Vector3(randomSize, randomSize, randomSize);
                fragment.SetActive(true);

                Rigidbody2D rb = fragment.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    float randomAngle = Random.Range(-_spreadAngle, _spreadAngle);
                    Vector2 direction = Quaternion.Euler(0, 0, playerRotationAngle + randomAngle) * Vector2.up;

                    rb.AddForce(direction * Random.Range(_firstForceMultiplier, _secondForceMultiplier), ForceMode2D.Impulse);
                }

                _smokeParticles.Play();
                _fragmentParticles.Play();
                StartCoroutine(SlowdownAndDisablePhysics(fragment));
            }
        }
    }

    private IEnumerator SlowdownAndDisablePhysics(GameObject fragment)
    {
        Rigidbody2D rb = fragment.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            yield return new WaitForSeconds(_destroyDelay - _slowdownDuration);

            float elapsedTime = 0f;
            Vector2 initialVelocity = rb.linearVelocity;
            while (elapsedTime < _slowdownDuration)
            {
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.Lerp(initialVelocity, Vector2.zero, elapsedTime / _slowdownDuration);
                    elapsedTime += Time.deltaTime;
                }
                yield return null;
            }

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }
        }

        Collider2D col = fragment.GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
    }
}