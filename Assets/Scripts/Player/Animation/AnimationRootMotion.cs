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

    // Dipanggil dari Animation Event di klip climb-up (di GameObject ini, satu tempat sama Animator).
    // Relay ke CharacterHandler di parent karena Animation Event cuma bisa manggil method
    // di GameObject yang sama dengan komponen Animator, bukan parent-nya.
    public void OnClimbUpAnimationComplete()
    {
        var handler = GetComponentInParent<CharacterHandler>();
        if (handler != null) handler.ExitHang();
    }

    private void OnAnimatorMove()
    {
        if (!IsUsingRootMotion)
            return;

        Vector3 delta = animator.deltaPosition;

        delta *= motionMultiplier;
        Vector3 posBefore = controller.transform.position;
        controller.Move(delta);
        Vector3 actualMoved = controller.transform.position - posBefore;

        // Debug.Log($"[ROOTMOTION] delta={delta} actualMoved={actualMoved} ratio={(delta.magnitude > 0.0001f ? actualMoved.magnitude / delta.magnitude : 0)}");
#if UNITY_EDITOR
        Debug.DrawRay(transform.position, delta * 5f, Color.red);
#endif
    }
}