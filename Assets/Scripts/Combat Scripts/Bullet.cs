using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _destroyingDistance;
    [SerializeField] private ParticleSystem _sparkParticles;
    [SerializeField] private ParticleSystem _smokeParticles;
    [SerializeField] private int _damage;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private BoxCollider2D _boxCollider;

    private Vector2 _linearVelocity;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _boxCollider = GetComponent<BoxCollider2D>();
        _rigidbody.linearVelocity = transform.up * _speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _linearVelocity = _rigidbody.linearVelocity;
        _rigidbody.linearVelocity = Vector2.zero;
        _boxCollider.enabled = false;

        if (collision.gameObject.GetComponent<EnemyAI>() != null)
        {
            Destroy(gameObject);
            collision.gameObject.GetComponent<EnemyEntity>().TakeDamage(_damage);
        }
        else
        {
            StartCoroutine(BulletShotCycle());
        }
    }

    private IEnumerator BulletShotCycle()
    {
        _spriteRenderer.enabled = false;
        _sparkParticles.Play();
        _smokeParticles.Play();

        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
    }

    private void Update()
    {
        if (Vector2.Distance(transform.position, CharacterMovement.Instance.transform.position) > _destroyingDistance)
        {
            Destroy(gameObject);
        }
    }

    public Vector2 GetLinearVelocity() => _linearVelocity;
}
