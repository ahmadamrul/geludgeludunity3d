using UnityEngine;

public class SwordTrailControl : MonoBehaviour
{
    [SerializeField] private TrailRenderer trail;

    void Awake()
    {
        if (trail == null) trail = GetComponent<TrailRenderer>();
        trail.emitting = false;
    }

    public void EnableTrail()
    {
        trail.Clear();
        trail.emitting = true;
    }

    public void DisableTrail() => trail.emitting = false;
}