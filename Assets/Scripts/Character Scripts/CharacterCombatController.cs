using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCombatController : MonoBehaviour
{
    public static CharacterCombatController Instance { get; private set; }

    [SerializeField] private CharacterVisual _characterVisual;
    [SerializeField] private Transform _shotPoint;
    [SerializeField] private CameraShaker _cameraShaker;

    [Header("Audio")]
    [SerializeField] private AudioSource _shotAudioSource;
    [SerializeField] private AudioSource _reloadingAudioSource;

    private CombatData[] _combatData = new CombatData[2];
    [SerializeField] private int[] _currentMagazineCapacities = new int[2];
    [SerializeField] private int[] _currentAmmunitions = new int[2];
    private GameObject[] _shotEffects = new GameObject[2];
    private GameObject[] _shotEffectsAlternative = new GameObject[2];
    private IShotEffect _currentShotEffect;
    private IShotEffect _currentShotEffectAlternative;
    private int _combatIndex;

    private ShootingMode _shootingMode;
    private float _spreadAngle;
    private float _fireRate;
    private float _reloadTime;
    private int _magazineCapacity;
    private int _bulletsUsedCount;
    private GameObject _bullet;
    private float _cameraShakeDuration;
    private float _cameraShakeAmount;
    private AudioClip _shotSound;
    private AudioClip _reloadingSound;
    private AudioClip _misfireSound;
    private Vector3 _shotPointPosiotion;

    private ShootingMode _shootingModeAlternative;
    private float _spreadAngleAlternative;
    private float _fireRateAlternative;
    private int _bulletsUsedCountAlternative;
    private GameObject _bulletAlternative;
    private float _cameraShakeDurationAlternative;
    private float _cameraShakeAmountAlternative;

    private float _shotCooldown;
    private float _shotCooldownAlternative;
    private int _bulletsCount;
    private int _bulletsCountAlternative;

    protected bool _isShooting = false;
    private bool _canShoot = true;
    protected Coroutine _shootingCoroutine;
    protected Coroutine _reloadingCoroutine;

    public event Action<int> CurrentMagazineCapacityChanged;
    public event Action<int> CurrentAmmunitionChanged;

    public void Initialize()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        if (GameInput.Instance != null)
        {
            GameInput.Instance.OnShootStarted += Player_OnShootStarted;
            GameInput.Instance.OnShootCanceled += Player_OnShootCanceled;
            GameInput.Instance.OnShootAlternativeStarted += Player_OnShootAlternativeStarted;
            GameInput.Instance.OnShootAlternativeCanceled += Player_OnShootAlternativeCanceled;
            GameInput.Instance.OnReloadPerformed += Player_OnReloadPerformed;
        }
        else
        {
            Debug.LogError("GameInput.Instance is not initialized!");
        }
    }

    private void Player_OnShootStarted(object sender, System.EventArgs e)
    {
        if (_canShoot)
        {
            Shooting();
        }
    }

    private void Shooting()
    {
        _isShooting = true;
        if (_shootingCoroutine == null)
        {
            switch (_shootingMode)
            {
                case ShootingMode.AUTOMATIC:
                    _shootingCoroutine = StartCoroutine(AutomaticShooting(
                        _fireRate,
                        _spreadAngle,
                        _bulletsUsedCount,
                        _bullet,
                        _currentShotEffect,
                        _cameraShakeDuration,
                        _cameraShakeAmount));
                    break;
                case ShootingMode.SEMI_AUTOMATIC:
                    _shootingCoroutine = StartCoroutine(SemiAutomaticShooting(
                        _spreadAngle,
                        _bulletsUsedCount,
                        _bullet,
                        _currentShotEffect,
                        _cameraShakeDuration,
                        _cameraShakeAmount));
                    break;
                case ShootingMode.BURST:
                    _shootingCoroutine = StartCoroutine(BurstShooting(
                        _fireRate,
                        _shotCooldown,
                        _spreadAngle,
                        _bulletsCount,
                        _bulletsUsedCount,
                        _bullet,
                        _currentShotEffect,
                        _cameraShakeDuration,
                        _cameraShakeAmount));
                    break;
                case ShootingMode.SHOTGUN:
                    _shootingCoroutine = StartCoroutine(ShotgunShooting(
                        _shotCooldown,
                        _spreadAngle,
                        _bulletsCount,
                        _bulletsUsedCount,
                        _bullet,
                        _currentShotEffect,
                        _cameraShakeDuration,
                        _cameraShakeAmount));
                    break;
            }
        }
    }

    private void Player_OnShootAlternativeStarted(object sender, System.EventArgs e)
    {
        ShootingAlternative();
    }

    private void ShootingAlternative()
    {
        _isShooting = true;
        if (_shootingCoroutine == null)
        {
            switch (_shootingModeAlternative)
            {
                case ShootingMode.AUTOMATIC:
                    _shootingCoroutine = StartCoroutine(AutomaticShooting(
                        _fireRateAlternative,
                        _spreadAngleAlternative,
                        _bulletsUsedCountAlternative,
                        _bulletAlternative,
                        _currentShotEffectAlternative,
                        _cameraShakeDurationAlternative,
                        _cameraShakeAmountAlternative));
                    break;
                case ShootingMode.SEMI_AUTOMATIC:
                    _shootingCoroutine = StartCoroutine(SemiAutomaticShooting(
                        _spreadAngleAlternative,
                        _bulletsUsedCountAlternative,
                        _bulletAlternative,
                        _currentShotEffectAlternative,
                        _cameraShakeDurationAlternative,
                        _cameraShakeAmountAlternative));
                    break;
                case ShootingMode.BURST:
                    _shootingCoroutine = StartCoroutine(BurstShooting(
                        _fireRateAlternative,
                        _shotCooldownAlternative,
                        _spreadAngleAlternative,
                        _bulletsCountAlternative,
                        _bulletsUsedCountAlternative,
                        _bulletAlternative,
                        _currentShotEffectAlternative,
                        _cameraShakeDurationAlternative,
                        _cameraShakeAmountAlternative));
                    break;
                case ShootingMode.SHOTGUN:
                    _shootingCoroutine = StartCoroutine(ShotgunShooting(
                        _shotCooldownAlternative,
                        _spreadAngleAlternative,
                        _bulletsCountAlternative,
                        _bulletsUsedCountAlternative,
                        _bulletAlternative,
                        _currentShotEffectAlternative,
                        _cameraShakeDurationAlternative,
                        _cameraShakeAmountAlternative));
                    break;
            }
        }
    }

    private IEnumerator AutomaticShooting(
        float fireRate,
        float spreadAngle,
        int bulletsUsedCount,
        GameObject bullet,
        IShotEffect shootEffect,
        float cameraShakeDuration,
        float cameraShakeAmount)
    {
        while (_isShooting)
        {
            if (UseBullets(bulletsUsedCount))
            {
                _cameraShaker.Shake(cameraShakeDuration, cameraShakeAmount);
                PlayShotSound(_shotSound);
                shootEffect.PlayShootingEffect();
                _characterVisual.StartShootingAnimation();
                Instantiate(bullet, _shotPoint.position, _shotPoint.rotation * CalculateBulletRotation(spreadAngle));
                yield return new WaitForSeconds(1f / fireRate);
            }
            else
            {
                PlayShotSound(_misfireSound);
                Debug.Log("Out of ammo! Reload required.");
                break;
            }
        }

        _shootingCoroutine = null;
    }

    private IEnumerator SemiAutomaticShooting(
        float spreadAngle,
        int bulletsUsedCount,
        GameObject bullet,
        IShotEffect shootEffect,
        float cameraShakeDuration,
        float cameraShakeAmount)
    {
        if (UseBullets(bulletsUsedCount))
        {
            _cameraShaker.Shake(cameraShakeDuration, cameraShakeAmount);
            PlayShotSound(_shotSound);
            shootEffect.PlayShootingEffect();
            _characterVisual.StartShootingAnimation();
            Instantiate(bullet, _shotPoint.position, _shotPoint.rotation * CalculateBulletRotation(spreadAngle));
            yield return new WaitUntil(() => !_isShooting);
        }
        else
        {
            PlayShotSound(_misfireSound);
            Debug.Log("Out of ammo! Reload required.");
        }

        _shootingCoroutine = null;
    }

    private IEnumerator BurstShooting(
        float fireRate,
        float shootCooldown,
        float spreadAngle,
        int bulletsCount,
        int bulletsUsedCount,
        GameObject bullet,
        IShotEffect shootEffect,
        float cameraShakeDuration,
        float cameraShakeAmount)
    {
        for (int i = 0; i < bulletsCount; i++)
        {
            if (UseBullets(bulletsUsedCount))
            {
                _cameraShaker.Shake(cameraShakeDuration, cameraShakeAmount);
                PlayShotSound(_shotSound);
                shootEffect.PlayShootingEffect();
                _characterVisual.StartShootingAnimation();
                Instantiate(bullet, _shotPoint.position, _shotPoint.rotation * CalculateBulletRotation(spreadAngle));
                yield return new WaitForSeconds(1f / fireRate);
            }
            else
            {
                PlayShotSound(_misfireSound);
                Debug.Log("Out of ammo! Reload required.");
                break;
            }
        }

        yield return new WaitForSeconds(shootCooldown);
        _shootingCoroutine = null;
    }

    private IEnumerator ShotgunShooting(
        float shootCooldown,
        float spreadAngle,
        int bulletsCount,
        int bulletsUsedCount,
        GameObject bullet,
        IShotEffect shootEffect,
        float cameraShakeDuration,
        float cameraShakeAmount)
    {
        if (UseBullets(bulletsUsedCount))
        {
            _cameraShaker.Shake(cameraShakeDuration, cameraShakeAmount);
            PlayShotSound(_shotSound);
            shootEffect.PlayShootingEffect();
            for (int i = 0; i < bulletsCount; i++)
            {
                _characterVisual.StartShootingAnimation();
                Instantiate(bullet, _shotPoint.position, _shotPoint.rotation * CalculateBulletRotation(_spreadAngle));
            }

            _isShooting = false;
            //yield return new WaitUntil(() => !_isShooting);
        }
        else
        {
            PlayShotSound(_misfireSound);
            Debug.Log("Out of ammo! Reload required.");
        }

        yield return new WaitForSeconds(0.1f);
        yield return new WaitForSeconds(_shotCooldown - 0.1f);
        _shootingCoroutine = null;
    }

    private bool UseBullets(int amount)
    {
        if (_currentMagazineCapacities[_combatIndex] >= amount)
        {
            _currentMagazineCapacities[_combatIndex] -= amount;
            CurrentMagazineCapacityChanged?.Invoke(_currentMagazineCapacities[_combatIndex]);
            return true;
        }
        else
        {
            return false;
        }
    }

    private Quaternion CalculateBulletRotation(float spreadAngle)
    {
        return Quaternion.Euler(0, 0, UnityEngine.Random.Range(-spreadAngle / 2, spreadAngle / 2));
    }

    private void PlayShotSound(AudioClip clip, float volume = 1f)
    {
        if (!_shotAudioSource.isPlaying)
        {
            _shotAudioSource.PlayOneShot(clip, volume);
        }
        else
        {
            _shotAudioSource.Stop();
            _shotAudioSource.PlayOneShot(clip, volume);
        }
    }

    private void Player_OnShootCanceled(object sender, System.EventArgs e)
    {
        _isShooting = false;
    }

    private void Player_OnShootAlternativeCanceled(object sender, System.EventArgs e)
    {
        _isShooting = false;
    }

    private void Player_OnReloadPerformed(object sender, System.EventArgs e)
    {
        if (_reloadingCoroutine == null)
        {
            _reloadingCoroutine = StartCoroutine(Reload());
        }
    }

    private IEnumerator Reload()
    {
        if (_currentAmmunitions[_combatIndex] > 0)
        {
            PlayReloadingSound(_reloadingSound);
            _characterVisual.StartReloadingAnimation();
            Debug.Log("Reloading...");
            yield return new WaitForSeconds(_reloadTime);

            int ammoNeeded = _magazineCapacity - _currentMagazineCapacities[_combatIndex];
            int ammoToReload = Mathf.Min(ammoNeeded, _currentAmmunitions[_combatIndex]);

            _currentMagazineCapacities[_combatIndex] += ammoToReload;
            _currentAmmunitions[_combatIndex] -= ammoToReload;

            CurrentAmmunitionChanged?.Invoke(_currentAmmunitions[_combatIndex]);
            CurrentMagazineCapacityChanged?.Invoke(_currentMagazineCapacities[_combatIndex]);

            Debug.Log("Reload complete!");
        }
        else
        {
            Debug.Log("No ammo left to reload!");
        }

        _reloadingCoroutine = null;
    }

    private void PlayReloadingSound(AudioClip clip, float volume = 1f)
    {
        if (!_reloadingAudioSource.isPlaying)
        {
            _reloadingAudioSource.PlayOneShot(clip, volume);
        }
    }

    public void InitializeParameters(CharacterData[] characters)
    {
        for (int i = 0; i < characters.Length; i++)
        {
            if (characters[i] != null)
            {
                _combatData[i] = characters[i].GetCombatData();
                _currentMagazineCapacities[i] = _combatData[i].GetMgazineCapacity();
                _currentAmmunitions[i] = _combatData[i].GetAmmunition();

                _shotEffects[i] = Instantiate(_combatData[i].GetShootEffect(), _shotPoint);
                _shotEffects[i].transform.SetParent(_shotPoint);
                _shotEffectsAlternative[i] = Instantiate(_combatData[i].GetShotEffectAlternative(), _shotPoint);
                _shotEffectsAlternative[i].transform.SetParent(_shotPoint);
            }
        }

        _combatIndex = 0;
        UpdateParameters(_combatIndex);
    }

    public void UpdateParameters(int index)
    {
        _shootingCoroutine = null;
        _reloadingCoroutine = null;
        _isShooting = false;

        _combatIndex = index;
        _shootingMode = _combatData[_combatIndex].GetShootingMode();
        _spreadAngle = _combatData[_combatIndex].GetSpreadAngle();        
        _reloadTime = _combatData[_combatIndex].GetReloadTime();
        _magazineCapacity = _combatData[_combatIndex].GetMgazineCapacity();
        _bulletsUsedCount = _combatData[_combatIndex].GetBulletsUsedCount();
        _bullet = _combatData[_combatIndex].GetBullet();
        _cameraShakeDuration = _combatData[_combatIndex].GetCameraShakeDuration();
        _cameraShakeAmount = _combatData[_combatIndex].GetCameraShakeAmount();
        _shotSound = _combatData[_combatIndex].GetShotSound();
        _reloadingSound = _combatData[_combatIndex].GetReloadingSound();
        _misfireSound = _combatData[_combatIndex].GetMisfireSound();
        _shotPointPosiotion = _combatData[_combatIndex].GetShotPointPosition();

        _shootingModeAlternative = _combatData[_combatIndex].GetShootingModeAlternative();
        _spreadAngleAlternative = _combatData[_combatIndex].GetSpreadAngleAlternative();        
        _bulletsUsedCountAlternative = _combatData[_combatIndex].GetBulletsUsedCountAlternative();
        _bulletAlternative = _combatData[_combatIndex].GetBulletAlternative();
        _cameraShakeDurationAlternative = _combatData[_combatIndex].GetCameraShakeDurationAlternative();
        _cameraShakeAmountAlternative = _combatData[_combatIndex].GetCameraShakeAmountAlternative();

        _fireRate = _combatData[_combatIndex].GetFireRate();
        _fireRateAlternative = _combatData[_combatIndex].GetFireRateAlternative();
        _shotCooldown = _combatData[_combatIndex].GetShotCooldown();
        _shotCooldownAlternative = _combatData[_combatIndex].GetShotCooldownAlternative();
        _bulletsCount = _combatData[_combatIndex].GetBulletsCount();
        _bulletsCountAlternative = _combatData[_combatIndex].GetBulletsCountAlternative();

        SwitchCurrentShotEffects(index);
        _shotPoint.transform.localPosition = _shotPointPosiotion;

        CurrentAmmunitionChanged?.Invoke(_currentAmmunitions[_combatIndex]);
        CurrentMagazineCapacityChanged?.Invoke(_currentMagazineCapacities[_combatIndex]);
    }

    private void SwitchCurrentShotEffects(int index)
    {
        _currentShotEffect = _shotEffects[index].GetComponent<IShotEffect>();
        _currentShotEffectAlternative = _shotEffectsAlternative[index].GetComponent<IShotEffect>();
    }

    public void SetCanShoot(bool flag)
    { 
        _canShoot = flag; 
    }

    public int GetCurrentMagazineCapacities() => _currentMagazineCapacities[_combatIndex];
    public int GetCurrentAmmunitions() => _currentAmmunitions[_combatIndex];
}
