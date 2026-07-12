using UnityEngine;

public class AnimationRootMotion : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterController controller;

    [Header("Settings")]
    [SerializeField] private float motionMultiplier = 1f;

    public bool IsUsingRootMotion { get; private set; }

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (controller == null)
            controller = GetComponentInParent<CharacterController>();
    }
    public void SetRootMotionEnabled(bool enable)
    {
        IsUsingRootMotion = enable;
    }
    public void SetMultiplier(float multiplier)
    {
        motionMultiplier = multiplier;
    }
    public void ResetMultiplier()
    {
        motionMultiplier = 1f;
    }

    private void OnAnimatorMove()
    {
        if (!IsUsingRootMotion)
            return;

        Vector3 delta = animator.deltaPosition;

        delta *= motionMultiplier;

        controller.Move(delta);
#if UNITY_EDITOR
        Debug.DrawRay(transform.position, delta * 5f, Color.red);
#endif
    }
}