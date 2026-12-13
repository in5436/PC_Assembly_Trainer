using UnityEngine;

public class LampController : MonoBehaviour
{
    [SerializeField] private Light lampLight;

    public void ToggleLight()
    {
        lampLight.enabled = !lampLight.enabled;
    }
}