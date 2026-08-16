using UnityEngine;

public class ClimbHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Refs")]
    [SerializeField] private CharacterHandler charHandler;
    [SerializeField] private CharacterController charCon;


    [Header("Detection")]
    [SerializeField] private LayerMask climbableLayer;
    [SerializeField] private float fowardCheckDistance = 0.6f;
    [SerializeField] private float headMargin = 0.2f;   // jarak dari puncak kepala turun dikit ke arah dada/mata
    [SerializeField] private float ledgeCheckOvershoot = 0.4f; // seberapa tinggi ray turun dicari di atas kepala

    [Header("State")]
    public bool CanGrabLedge;
    public Vector3 LedgePoint { get; private set; }
    public Vector3 LedgeNormal { get; private set; }
    public Vector3 StandPoint { get; private set; }

    [Header("Climb Up")]
    [SerializeField] private float standInwardOffset = 0.5f; // seberapa jauh maju ke atas ledge dari bibirnya, dipake buat snap posisi akhir climb-up


    void Awake()
    {
        if (charHandler == null) charHandler = GetComponent<CharacterHandler>();
        if (charCon == null) charCon = GetComponent<CharacterController>();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        DetectLedge();
    }
    private void DetectLedge()
    {
        CanGrabLedge = false;

        float topOfCapsule = charCon.center.y + (charCon.height / 2f);

        // Origin ray depan: dari deket kepala, turun dikit (headMargin) biar gak nembus di atas kepala
        Vector3 origin = transform.position + Vector3.up * (topOfCapsule - headMargin);

        Debug.DrawRay(origin, transform.forward * fowardCheckDistance, Color.cyan);

        if (!Physics.Raycast(origin, transform.forward, out RaycastHit wallHit, fowardCheckDistance, climbableLayer))
        {
            return;
        }
        // Ray edge: mulai dari atas kepala + overshoot, turun cari permukaan ledge
        Vector3 downOrigin = wallHit.point + Vector3.up * ledgeCheckOvershoot + (-wallHit.normal) * 0.1f;
        float downRayLength = ledgeCheckOvershoot + 2f; // overshoot + 2m turun biar bisa nyari ledge yang lebih rendah dari kepala

        Debug.DrawRay(downOrigin, Vector3.down * downRayLength, Color.magenta);

        if (!Physics.Raycast(downOrigin, Vector3.down, out RaycastHit edgeHit, downRayLength, climbableLayer))
            return;

        CanGrabLedge = true;
        LedgePoint = new Vector3(wallHit.point.x, edgeHit.point.y, wallHit.point.z);
        LedgeNormal = wallHit.normal;
        // Titik berdiri di atas ledge — dipake buat snap posisi akhir climb-up biar selalu presisi
        // walau root motion klip animasi gak persis pas nyampe di sana.
        StandPoint = LedgePoint + (-wallHit.normal) * standInwardOffset;
    }
    public bool DetectLedgeAt(Vector3 pos, Vector3 forward, out Vector3 ledgePoint, out Vector3 ledgeNormal)
    {
        ledgePoint = default;
        ledgeNormal = default;

        float topOfCapsule = charCon.center.y + (charCon.height / 2f);
        Vector3 origin = pos + Vector3.up * (topOfCapsule - headMargin);

        Debug.DrawRay(origin, forward * fowardCheckDistance, Color.yellow);

        if (!Physics.Raycast(origin, forward, out RaycastHit wallHit, fowardCheckDistance, climbableLayer))
            return false;

        Vector3 downOrigin = wallHit.point + Vector3.up * ledgeCheckOvershoot + (-wallHit.normal) * 0.1f;
        float downRayLength = ledgeCheckOvershoot + 2f;

        Debug.DrawRay(downOrigin, Vector3.down * downRayLength, Color.yellow);

        if (!Physics.Raycast(downOrigin, Vector3.down, out RaycastHit edgeHit, downRayLength, climbableLayer))
            return false;

        ledgePoint = new Vector3(wallHit.point.x, edgeHit.point.y, wallHit.point.z);
        ledgeNormal = wallHit.normal;
        return true;
    }

    public bool ProbeLedgeFrom(Vector3 origin, Vector3 forward, out Vector3 ledgePoint, out Vector3 ledgeNormal)
    {
        ledgePoint = default;
        ledgeNormal = default;

        Debug.DrawRay(origin, forward * fowardCheckDistance, Color.yellow);

        if (!Physics.Raycast(origin, forward, out RaycastHit wallHit, fowardCheckDistance, climbableLayer))
            return false;

        Vector3 downOrigin = wallHit.point + Vector3.up * ledgeCheckOvershoot + (-wallHit.normal) * 0.1f;
        if (!Physics.Raycast(downOrigin, Vector3.down, out RaycastHit edgeHit, ledgeCheckOvershoot + 2f, climbableLayer))
            return false;

        ledgePoint = new Vector3(wallHit.point.x, edgeHit.point.y, wallHit.point.z);
        ledgeNormal = wallHit.normal;
        return true;
    }
    void OnDrawGizmos()
    {
        Gizmos.color = CanGrabLedge ? Color.green : Color.red;
        Gizmos.DrawWireSphere(LedgePoint, 0.1f);
    }
}
