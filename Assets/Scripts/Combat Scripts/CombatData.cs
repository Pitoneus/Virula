using UnityEngine;

[CreateAssetMenu(fileName = "NewCombatData", menuName = "Characters/CombatData")]
public class CombatData : ScriptableObject
{
    [Header("Main Gun Parameters")]
    [SerializeField] private string _name;
    [SerializeField] private ShootingMode _mode;
    [SerializeField] private float _spreadAngle;
    [SerializeField] private float _reloadTime;
    [SerializeField] private int _magazineCapacity;
    [SerializeField] private int _ammunition;
    [SerializeField] private int _bulletsUsedCount;
    [SerializeField] private GameObject _bullet;
    [SerializeField] private GameObject _shotEffect;
    [SerializeField] private float _cameraShakeDuration;
    [SerializeField] private float _cameraShakeAmount;
    [SerializeField] private AudioClip _shotSound;
    [SerializeField] private AudioClip _reloadingSound;
    [SerializeField] private AudioClip _misfireSound;
    [SerializeField] private Vector3 _shotPointPosition;

    [Header("Alternative Gun Parameters")]
    [SerializeField] private ShootingMode _modeAlternative;
    [SerializeField] private float _spreadAngleAlternative;
    [SerializeField] private int _bulletsUsedCountAlternative;
    [SerializeField] private GameObject _bulletAlternative;
    [SerializeField] private GameObject _shotEffectAlternative;
    [SerializeField] private float _cameraShakeDurationAlternative;
    [SerializeField] private float _cameraShakeAmountAlternative;

    [Header("Other Gun Parameters")]
    [SerializeField] private float _fireRate;
    [SerializeField] private float _fireRateAlternative;
    [SerializeField] private float _shotCooldown;
    [SerializeField] private float _shotCooldownAlternative;
    [SerializeField] private int _bulletsCount;
    [SerializeField] private int _bulletsCountAlternative;

    public string GetName() => _name;
    public ShootingMode GetShootingMode() => _mode;
    public float GetSpreadAngle() => _spreadAngle;
    public float GetReloadTime() => _reloadTime;
    public int GetMgazineCapacity() => _magazineCapacity;
    public int GetAmmunition() => _ammunition;
    public int GetBulletsUsedCount() => _bulletsUsedCount;
    public GameObject GetBullet() => _bullet;
    public GameObject GetShootEffect() => _shotEffect;
    public float GetCameraShakeDuration() => _cameraShakeDuration;
    public float GetCameraShakeAmount() => _cameraShakeAmount;
    public AudioClip GetShotSound() => _shotSound;
    public AudioClip GetReloadingSound() => _reloadingSound;
    public AudioClip GetMisfireSound() => _misfireSound;
    public Vector3 GetShotPointPosition() => _shotPointPosition;

    public ShootingMode GetShootingModeAlternative() => _modeAlternative;
    public float GetSpreadAngleAlternative() => _spreadAngleAlternative;
    public int GetBulletsUsedCountAlternative() => _bulletsUsedCountAlternative;
    public GameObject GetBulletAlternative() => _bulletAlternative;
    public GameObject GetShotEffectAlternative() => _shotEffectAlternative;
    public float GetCameraShakeDurationAlternative() => _cameraShakeDurationAlternative;
    public float GetCameraShakeAmountAlternative() => _cameraShakeAmountAlternative;

    public float GetFireRate() => _fireRate;
    public float GetFireRateAlternative() => _fireRateAlternative;
    public float GetShotCooldown() => _shotCooldown;
    public float GetShotCooldownAlternative() => _shotCooldownAlternative;
    public int GetBulletsCount() => _bulletsCount;
    public int GetBulletsCountAlternative() => _bulletsCountAlternative;
}
