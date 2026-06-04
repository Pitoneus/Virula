using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlashlightController : MonoBehaviour
{
    [SerializeField] Light2D _flashlight;

    public void Initialize()
    {
        GameInput.Instance.OnFlashlightPerformed += Player_OnFlashlightPerformed;
    }

    private void Player_OnFlashlightPerformed(object sender, System.EventArgs e)
    {
        _flashlight.enabled = !_flashlight.enabled;
    }
}
