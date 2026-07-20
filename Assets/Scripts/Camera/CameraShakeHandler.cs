using UnityEngine;
using Unity.Cinemachine;

public class CameraShakeHandler : MonoBehaviour
{
    public static CameraShakeHandler Instance;

    [SerializeField] private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        if (impulseSource == null)
            impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Shake(float force = 1f)
    {
        if (impulseSource != null) impulseSource.GenerateImpulse(force);
    }
}