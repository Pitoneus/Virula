using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    [SerializeField] private Vector3 _offset;

    private void LateUpdate()
    {
        transform.position = CharacterMovement.Instance.transform.position + _offset;
    }
}
