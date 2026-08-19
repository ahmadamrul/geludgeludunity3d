using UnityEngine;

[RequireComponent(typeof(Animator))]
public class FootIK : MonoBehaviour
{
    [Header("Layers")]
    public LayerMask groundLayer = ~0;

    [Header("Raycast")]
    public float raycastUpDistance = 0.5f;
    public float raycastDownDistance = 1.5f;

    [Header("Offset")]
    public float footYOffset = 0.08f;      // jarak sole ke pivot bone kaki
    public float pelvisAdjustSpeed = 0.28f;
    public float footPositionSpeed = 0.5f;

    [Header("Weights")]
    [Range(0, 1)] public float footPositionWeight = 1f;
    [Range(0, 1)] public float footRotationWeight = 1f;
    public bool usePelvisAdjustment = true;

    Animator anim;
    Vector3 leftFootIKPos, rightFootIKPos;
    Quaternion leftFootIKRot, rightFootIKRot;
    Vector3 leftFootNormal = Vector3.up, rightFootNormal = Vector3.up;
    float lastPelvisY, lastLeftY, lastRightY;
    [Header("Limits")]
    public float maxFootAdjustDistance = 0.35f;  // max jarak kaki bisa dinaikin/turunin

    [Header("Auto Disable")]
    public float flatnessTolerance = 0.05f;      // beda tinggi kaki dianggap datar
    public float normalFlatThreshold = 0.98f;    // dot(hit.normal, up) > ini = datar
    public float speedDisableThreshold = 3f;     // matiin IK kalau speed > ini
    public float weightLerpSpeed = 8f;           // seberapa cepet blend on/off

    CharacterController charCon;
    float currentIKWeight = 1f;
    void Start()
    {
        anim = GetComponent<Animator>();
        charCon = GetComponentInParent<CharacterController>(); // atau assign manual
    }
    bool ShouldDisableIK()
    {
        if (charCon != null && !charCon.isGrounded) return true;
        if (charCon != null && charCon.velocity.magnitude > speedDisableThreshold) return true;

        if (leftFootIKPos != Vector3.zero && rightFootIKPos != Vector3.zero)
        {
            float heightDiff = Mathf.Abs(leftFootIKPos.y - rightFootIKPos.y);
            bool leftFlat = Vector3.Dot(leftFootNormal, Vector3.up) > normalFlatThreshold;
            bool rightFlat = Vector3.Dot(rightFootNormal, Vector3.up) > normalFlatThreshold;

            if (heightDiff < flatnessTolerance && leftFlat && rightFlat) return true;
        }

        return false;
    }
    void OnAnimatorIK(int layerIndex)
    {
        if (anim == null) return;

        MoveFootToIKPoint(AvatarIKGoal.LeftFoot, leftFootIKPos, leftFootIKRot, ref lastLeftY);
        MoveFootToIKPoint(AvatarIKGoal.RightFoot, rightFootIKPos, rightFootIKRot, ref lastRightY);

        // Target weight berdasarkan kondisis
        float targetWeight = ShouldDisableIK() ? 0f : footPositionWeight;
        currentIKWeight = Mathf.Lerp(currentIKWeight, targetWeight, Time.deltaTime * weightLerpSpeed);

        if (usePelvisAdjustment && currentIKWeight > 0.01f) MovePelvisHeight();

        anim.SetIKPositionWeight(AvatarIKGoal.LeftFoot, currentIKWeight);
        anim.SetIKRotationWeight(AvatarIKGoal.LeftFoot, footRotationWeight * currentIKWeight);
        anim.SetIKPositionWeight(AvatarIKGoal.RightFoot, currentIKWeight);
        anim.SetIKRotationWeight(AvatarIKGoal.RightFoot, footRotationWeight * currentIKWeight);
    }

    void FixedUpdate()
    {
        if (anim == null) return;
        AdjustFootTarget(ref leftFootIKPos, HumanBodyBones.LeftFoot);
        AdjustFootTarget(ref rightFootIKPos, HumanBodyBones.RightFoot);
        FootPositionSolver(leftFootIKPos, ref leftFootIKPos, ref leftFootIKRot, ref leftFootNormal);
        FootPositionSolver(rightFootIKPos, ref rightFootIKPos, ref rightFootIKRot, ref rightFootNormal);
    }

    void AdjustFootTarget(ref Vector3 footPos, HumanBodyBones foot)
    {
        footPos = anim.GetBoneTransform(foot).position;
        footPos.y = transform.position.y + raycastUpDistance;
    }

    void FootPositionSolver(Vector3 fromRayPos, ref Vector3 footIKPos,
                        ref Quaternion footIKRot, ref Vector3 footNormal)
    {
        if (Physics.Raycast(fromRayPos, Vector3.down, out RaycastHit hit,
                            raycastUpDistance + raycastDownDistance, groundLayer))
        {
            float groundY = hit.point.y + footYOffset;
            float distFromBody = groundY - transform.position.y;

            if (Mathf.Abs(distFromBody) > maxFootAdjustDistance)
            {
                footIKPos = Vector3.zero;
                footNormal = Vector3.up;
                return;
            }

            footIKPos = fromRayPos;
            footIKPos.y = groundY;
            footNormal = hit.normal;

            Quaternion targetRot = Quaternion.FromToRotation(Vector3.up, hit.normal) * transform.rotation;
            footIKRot = Quaternion.Slerp(transform.rotation, targetRot, 0.5f);
            return;
        }
        footIKPos = Vector3.zero;
        footNormal = Vector3.up;
    }

    void MoveFootToIKPoint(AvatarIKGoal foot, Vector3 posIK, Quaternion rotIK, ref float lastY)
    {
        Vector3 targetIKPos = anim.GetIKPosition(foot);
        if (posIK != Vector3.zero)
        {
            targetIKPos = transform.InverseTransformPoint(targetIKPos);
            Vector3 posLocal = transform.InverseTransformPoint(posIK);
            float y = Mathf.Lerp(lastY, posLocal.y, footPositionSpeed);
            targetIKPos.y += y;
            lastY = y;
            targetIKPos = transform.TransformPoint(targetIKPos);
            anim.SetIKRotation(foot, rotIK);
        }
        anim.SetIKPosition(foot, targetIKPos);
    }

    void MovePelvisHeight()
    {
        if (leftFootIKPos == Vector3.zero || rightFootIKPos == Vector3.zero || lastPelvisY == 0)
        {
            lastPelvisY = anim.bodyPosition.y;
            return;
        }

        float lOffset = leftFootIKPos.y - transform.position.y;
        float rOffset = rightFootIKPos.y - transform.position.y;
        float totalOffset = (lOffset < rOffset) ? lOffset : rOffset;

        Vector3 newPelvis = anim.bodyPosition + Vector3.up * totalOffset;
        newPelvis.y = Mathf.Lerp(lastPelvisY, newPelvis.y, pelvisAdjustSpeed);
        anim.bodyPosition = newPelvis;
        lastPelvisY = anim.bodyPosition.y;
    }
}


/* ============================================================
 * FOOT IK — TUNING GUIDE
 * ============================================================
 * Field                    | Default | Naikin kalau...            | Turunin kalau...
 * -------------------------|---------|----------------------------|---------------------------------
 * Foot Y Offset            | 0.08    | Kaki tenggelem             | Kaki melayang
 * Max Foot Adjust Distance | 0.35    | Step medium harus kena IK  | Kaki jadi panjang / patah aneh
 * Speed Disable Threshold  | 3.0     | IK mati kepagian pas jalan | IK masih aktif pas lari
 * Flatness Tolerance       | 0.05    | Flat ground masih ke-IK-in | Slope landai ke-detect flat
 * Normal Flat Threshold    | 0.98    | Slope tipis masih aktif IK | Ramp landai ga aktif IK
 * Weight Lerp Speed        | 8.0     | Transisi lambat / patah    | Transisi terlalu abrupt
 * ============================================================ */