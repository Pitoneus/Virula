using UnityEngine;

public class EnemyEntity : MonoBehaviour
{
    [SerializeField] private int _maxHealth;
    [SerializeField] private int _damage;
    [SerializeField] private ParticleSystem _blood;
    [SerializeField] private GameObject[] _bloodShot;
    [SerializeField] private GameObject[] _bloodDeath;
    [SerializeField] private Vector2 _bloodSizeRange = new Vector2(0f, 0f);

    private EnemyAI _enemyAI;
    private int _currentHealth;

    private void Awake()
    {
        _enemyAI = GetComponent<EnemyAI>();
    }

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("Attack to player");
        if (collision.GetComponent<CharacterStats>() != null)
        {
            collision.GetComponent<CharacterStats>().TakeDamage(_damage);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Bullet>() != null)
        {
            // Получаем точку контакта
            ContactPoint2D contact = collision.contacts[0];
            Vector2 collisionPoint = contact.point;

            ParticleSystem blood = Instantiate(_blood, collisionPoint, collision.transform.rotation * _blood.transform.rotation);
            blood.Play();

            float randomZRotation = Random.Range(0f, 360f);
            Quaternion randomRotation = Quaternion.Euler(0, 0, randomZRotation);

            // Спавним объект с случайным поворотом
            GameObject bloodShot = Instantiate(
                _bloodShot[Random.Range(0, _bloodShot.Length)], // Случайный префаб из массива
                transform.position,                             // Позиция спавна
                randomRotation                                 // Случайный поворот по оси Z
            );
            bloodShot.transform.localScale = GetRandomSize();
        }
    }

    private Vector3 GetRandomSize()
    {
        float randomSize = Random.Range(_bloodSizeRange.x, _bloodSizeRange.y);
        return new Vector3(randomSize, randomSize, randomSize);
    }

    public void TakeDamage(int damage)
    {
        if (_enemyAI.isActive)
        {
            _currentHealth -= damage;
            Instantiate(_blood, transform.position, Quaternion.Euler(0, 0, Random.Range(0f, 360f)));
            CheckDeath();
        }
    }

    private void CheckDeath()
    {
        if (_currentHealth <= 0)
        {
            //_enemyAI.StopEnemy();
            //_audioSource.Stop();

            //_bloodEffect.Play();

            float randomZRotation = Random.Range(0f, 360f);
            Quaternion randomRotation = Quaternion.Euler(0, 0, randomZRotation);

            // Спавним объект с случайным поворотом
            GameObject bloodDeath = Instantiate(
                _bloodDeath[Random.Range(0, _bloodDeath.Length)], // Случайный префаб из массива
                transform.position,                             // Позиция спавна
                randomRotation                                 // Случайный поворот по оси Z
            );
            bloodDeath.transform.localScale = GetRandomSize();

            gameObject.SetActive(false);
        }
    }
}
