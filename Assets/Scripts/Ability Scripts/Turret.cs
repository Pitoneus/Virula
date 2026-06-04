using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private float _lifeTime;
    [SerializeField] private float _fireRate;
    [SerializeField] private Transform _gunObject;
    [SerializeField] private GameObject _bullet;
}
