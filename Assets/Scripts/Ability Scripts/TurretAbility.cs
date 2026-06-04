using UnityEngine;

public class TurretAbility : MonoBehaviour, IAbility
{
    [SerializeField] private GameObject _turretObject;
    [SerializeField] private float _setupRadius;

    private bool _isActivationProcess = false;

    private void OnEnable()
    {
        GameInput.Instance.OnShootPerformed += Player_OnShootPerformed;
    }

    private void OnDisable()
    {
        GameInput.Instance.OnShootPerformed -= Player_OnShootPerformed;
    }

    private void Player_OnShootPerformed(object sender, System.EventArgs e)
    {
        if (_isActivationProcess)
        {
            SpawnTurret();
            _isActivationProcess = false;
            CharacterCombatController.Instance.SetCanShoot(true);
        }
    }

    void IAbility.ActivateAbility()
    {
        _isActivationProcess = true;
        CharacterCombatController.Instance.SetCanShoot(false);
        Debug.Log("Ожидание нажатия кнопки выстрела для установки турели...");
    }

    void IAbility.DeactivateAbility()
    {
        _isActivationProcess = false;
        CharacterCombatController.Instance.SetCanShoot(true);
        Debug.Log("Установка турели отменена.");
    }

    private void SpawnTurret()
    {
        Vector2 cursorPosition = GetCursorWorldPosition();

        if (Vector2.Distance(transform.position, cursorPosition) <= _setupRadius)
        {
            Instantiate(_turretObject, cursorPosition, Quaternion.identity);
            Debug.Log("Турель установлена!");
        }
        else
        {
            Debug.Log("Точка установки турели находится за пределами радиуса.");
        }
    }

    private Vector2 GetCursorWorldPosition()
    {
        Vector3 cursorScreenPosition = Input.mousePosition;
        Vector3 cursorWorldPosition = Camera.main.ScreenToWorldPoint(cursorScreenPosition);
        return new Vector2(cursorWorldPosition.x, cursorWorldPosition.y);
    }
}
