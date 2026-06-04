using UnityEngine;

public abstract class DestructibleObject : MonoBehaviour
{
    protected bool _isDestroying = false;

    protected void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_isDestroying)
        {
            Bullet bullet = collision.gameObject.GetComponent<Bullet>();
            if (bullet != null)
            {
                DestroyObject(bullet);
                _isDestroying |= true;
            }
        }
    }

    protected abstract void DestroyObject(Bullet bullet);
}
