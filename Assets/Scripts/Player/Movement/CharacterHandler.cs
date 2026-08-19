using System;
using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

public enum RollDirection
{
        Forward,
        Back,
        Left,
        Right
}
[RequireComponent(typeof(CharacterController))]
public class CharacterHandler : MonoBehaviour
{
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] float speed;
        [SerializeField] float speedRunning = 5f;
        [SerializeField] float maxJumpHeight;
        [SerializeField] float maxJumpTime = 0.5f; // Durasi maksimum lompatan dalam detik
        [SerializeField] float initialJumpVelocity;
        [SerializeField] float gravity = -9.81f;
        [SerializeField] float groundedGravity = -0.05f;
        [SerializeField] float rotationSpeed = 10f;
        [SerializeField] private AnimationRootMotion rootMotion;
        [SerializeField] private PlayerInputBattle pib;
        [SerializeField] InputSystem_Actions playerInput;
        [SerializeField] Transform cameraTransfrom;
        public CharacterController charCon;
        private Vector2 moveInput;
        private Vector3 velocity;
        [SerializeField] bool isSprinting;
        public bool isAttacking = false;
        public bool isCanMove = true;

        public bool isBlocking;
        public bool isJumpBack = false;
        public bool canJump = true;

        [Header("Jump")]
        [SerializeField] private float jumpCooldown = 1.0f;
        [SerializeField] private float rollCooldown = 1.0f;
        [SerializeField] private float doubleJumpCooldownMultiplier = 2f;

        [SerializeField] private float nextJumpTime;
        [SerializeField] private float nextRollTime;
        [SerializeField] private int jumpCount = 0; // Track berapa kali jump
        [SerializeField] private float doubleJumpWindow = 0.4f; // Waktu untuk double jump (detik)
        [SerializeField] private float doubleJumpMultiplier = 1.5f; // tinggi double jump (meter)
        [SerializeField] private float fallGrace = 0.3f; // lama melayang sebelum dianggap jatuh

        [SerializeField] private float timeInAir = 0f; // Hitung waktu udara

        [SerializeField] private bool isFallingNow = false;
        [Header("Debug")]
        [SerializeField] private bool isGroundedDebug;
        [SerializeField] private float velocityYDebug;

        [Header("Roll")]
        [SerializeField] private float rollSpeed = 10f; // Durasi cooldown dalam detik
        [SerializeField] private bool isRolling;
        public bool IsRolling => isRolling;
        [SerializeField] private float rollTime;
        public bool isSwordEquipped = false;
        public bool isLockingOn = false;

        [Header("Climb")]
        [SerializeField] private ClimbHandler climbHandler;
        public bool isHanging = false;
        [SerializeField] private float hangGrabOffset = 0.35f;

        [SerializeField] private float hangRootDropOffset = 1.4f; // jarak dari ledge ke pinggul/root pas gantung
        [SerializeField] private float climbUpMotionMultiplier = 1.3f; // gedein/kecilin jarak gerak root motion climb-up
        [SerializeField] private float climbUpDuration = 1.133f; // durasi klip "Braced Hang To Crouch", dipake buat lerp posisi manual
        private bool isClimbingUp = false;
        private Coroutine climbUpRoutine;

        [SerializeField] private float shimmySpeed = 1.5f; // kecepatan shimmy kiri/kanan saat gantung
        [SerializeField] private float shimmyEdgeCheckDistance = 0.35f; // jarak pemeriksaan edge saat shimmy
        [SerializeField] private float hangSettleDelay = 0.35f; // jeda setelah nempel ledge sebelum input diterima
        [SerializeField] private float hangEnterTime;
        [SerializeField] private float hangReGrabCooldown = 0.5f;
        [SerializeField] private float nextHangTime;
        [SerializeField] private float postDropFallDelay = 0.3f;
        [SerializeField] private float allowFallCheckTime;
        [SerializeField] private float verticalInput;
        [SerializeField] private float horizontalInput;

        [Header("Ledge Balance")]
        public LayerMask groundMask;
        public float tipOverPushSpeed = 3f;

        Animator playerAnim;
        [Header("Air Detection")]
        [SerializeField] private float airCoyoteTime = 0.15f; // tolerance buat root motion lift
        private float lastGroundedTime;
        void Awake()
        {
                playerInput = new InputSystem_Actions();
                charCon = GetComponent<CharacterController>();
                rootMotion = GetComponentInChildren<AnimationRootMotion>();
                if (pib == null) pib = GetComponent<PlayerInputBattle>();
                Cursor.lockState = CursorLockMode.Locked;
                SetupJumpVariables();
                if (playerStats == null) playerStats = GetComponent<PlayerStats>();
                if (climbHandler == null) climbHandler = GetComponent<ClimbHandler>();
                playerAnim = GetComponentInChildren<Animator>();
        }
        void SetupJumpVariables()
        {
                float timeToApex = maxJumpTime / 2f; // Setengah dari waktu maksimum lompatan
                gravity = (-2 * maxJumpHeight) / Mathf.Pow(timeToApex, 2);
                initialJumpVelocity = (2 * maxJumpHeight) / timeToApex;
        }

        private void OnEnable()
        {
                playerInput.Player.Enable();
                playerInput.Player.Move.performed += OnMove;
                playerInput.Player.Move.canceled += OnMove;
                playerInput.Player.Jump.performed += OnJump;
                playerInput.Player.Sprint.performed += OnSprint;
                playerInput.Player.Sprint.canceled += OnSprint;
        }

        void OnDisable()
        {
                playerInput.Player.Move.performed -= OnMove;
                playerInput.Player.Move.canceled -= OnMove;
                playerInput.Player.Jump.performed -= OnJump;
                playerInput.Player.Sprint.performed -= OnSprint;
                playerInput.Player.Sprint.canceled -= OnSprint;
                playerInput.Player.Disable();
        }

        private void OnSprint(InputAction.CallbackContext context)
        {
                if (context.performed && !isAttacking && isCanMove)
                {
                        isSprinting = true;
                }
                else if (isSprinting && isAttacking)
                {
                        isSprinting = false;
                }
                else
                {
                        isSprinting = false;
                }
        }
        void OnMove(InputAction.CallbackContext context)
        {
                if (context.phase == InputActionPhase.Performed)
                {
                        moveInput = context.ReadValue<Vector2>();

                }
                else if (context.phase == InputActionPhase.Canceled)
                {
                        moveInput = Vector2.zero;

                }
        }

        void OnJump(InputAction.CallbackContext context)
        {
                if (!context.performed)
                        return;

                if (isHanging || isClimbingUp)
                {
                        //Debug.Log("[JUMP-BLOCKED] guard hit");
                        return;
                }
                if (!isSwordEquipped)
                {
                        if (!canJump) return;

                        if (charCon.isGrounded)
                        {
                                if (Time.time < nextJumpTime) return;
                                velocity.y = initialJumpVelocity;
                                AnimationManager.instance.SetBool("Jump", true);

                                jumpCount = 1; // Reset jump count saat di tanah
                                timeInAir = 0f; // Reset waktu udara saat di tanah
                                nextJumpTime = Time.time + jumpCooldown;
                                return;
                        }
                        // Jika sudah di udara, cek apakah bisa double jump
                        if (jumpCount < 2 && timeInAir < doubleJumpWindow)
                        {
                                velocity.y = initialJumpVelocity * doubleJumpMultiplier;
                                AnimationManager.instance.SetBool("DoubleJump", true);
                                jumpCount = 2;

                                nextJumpTime = Time.time + jumpCooldown * doubleJumpCooldownMultiplier;

                        }
                        return;
                }

                // Cek apakah boleh roll
                if (!CanRoll())
                        return;

                // Tidak lock-on = selalu roll depan
                if (!isLockingOn)
                {
                        PlayRoll(RollDirection.Forward);
                        return;
                }

                // Lock-on = roll sesuai arah input
                if (moveInput.y > 0.1f)
                {
                        //Debug.Log($"[DBG] OnJump masuk. isSwordEquipped={isSwordEquipped}");
                        PlayRoll(RollDirection.Forward);
                }
                else if (moveInput.y < -0.1f)
                {
                        PlayRoll(RollDirection.Back);
                }
                else if (moveInput.x > 0.1f)
                {
                        PlayRoll(RollDirection.Right);
                }
                else if (moveInput.x < -0.1f)
                {
                        PlayRoll(RollDirection.Left);
                }
                else
                {
                        // Kalau tidak ada input, default backstep
                        PlayRoll(RollDirection.Back);
                }

        }
        private bool CanRoll()
        {
                bool grounded = isAttacking ? true : charCon.isGrounded;
                return !isRolling && grounded && Time.time >= nextRollTime;
        }
        private IEnumerator JumpBackMove(float duration, float distance)
        {
                float elapsed = 0f;
                Vector3 moveDirection = -transform.forward * (distance / duration); // speed to move backward

                while (elapsed < duration)
                {
                        charCon.Move(moveDirection * Time.deltaTime);
                        elapsed += Time.deltaTime;
                        yield return null;
                }

                // Stop jump back
                isJumpBack = false;
                AnimationManager.instance.SetBool("JumpBack", false);
        }


        private IEnumerator RollCoroutine()
        {
                isRolling = true;
                AnimationManager.instance.SetBool("Rolling", true);
                Vector3 rollDirection = transform.forward * rollSpeed;
                // Durasi roll 
                float elapsedTime = 0f;
                while (elapsedTime < rollTime)
                { // Terapkan gerakan roll 
                        charCon.Move(rollDirection * Time.deltaTime);
                        // Terapkan gravitasi 
                        if (!charCon.isGrounded)
                        {
                                velocity.y += gravity * Time.deltaTime;
                        }
                        else
                        {
                                velocity.y = groundedGravity; // Reset gravitasi saat di tanah
                        }
                        elapsedTime += Time.deltaTime;
                        yield return null;
                }
                AnimationManager.instance.SetBool("Rolling", false);
                nextRollTime = Time.time + rollCooldown;
                isRolling = false;
        }
        void Update()
        {
                if (charCon.isGrounded) lastGroundedTime = Time.time;

                if ((isAttacking || isBlocking) && (ShouldTipOver || IsInAir))
                {
                        if (pib != null) pib.CancelAttackState();
                        isAttacking = false;
                        isBlocking = false;
                        velocity.y = -1f;  // kick start falling
                }
                isFallingNow = !IsEffectivelyGrounded && velocity.y < -2f && timeInAir > fallGrace && jumpCount < 2 && !isRolling && !isAttacking && !playerStats.isHit && Time.time >= allowFallCheckTime;
                AnimationManager.instance.SetBool("IsGrounded", IsEffectivelyGrounded);
                AnimationManager.instance.SetBool("IsFalling", isFallingNow);

                isGroundedDebug = charCon.isGrounded;

                if (!isHanging && !charCon.isGrounded && jumpCount > 0 && !isRolling && !isAttacking && climbHandler.CanGrabLedge && Time.time >= nextHangTime + hangReGrabCooldown)
                {
                        EnterHang();
                        //        / Debug.Log($"[DBG] EnterHang. isHanging={isHanging} isCanMove={isCanMove} isAttacking={isAttacking}");
                }

                if (isHanging)
                {
                        if (rootMotion.IsUsingRootMotion) rootMotion.SetRootMotionEnabled(false);
                        HangUpdate();
                        return;
                }
                if (!isCanMove)
                {
                        AnimationManager.instance.SetFloat("Speed", 0);
                        return; // Kunci pergerakan jika isCanMove false
                }

                if (IsEffectivelyGrounded && velocity.y < 0)
                {
                        velocity.y = -2f; // Reset gravity effect when grounded
                        AnimationManager.instance.SetBool("Jump", false);
                        AnimationManager.instance.SetBool("DoubleJump", false);
                        jumpCount = 0; // Reset jump count saat di tanah
                }
                if (isAttacking || isBlocking)
                {
                        return;
                }

                //camera depan
                Vector3 desiredMovePos;

                if (isLockingOn)
                {
                        // Saat locking on, WASD mengikuti arah relatif dari player
                        Vector3 forward = transform.forward;
                        Vector3 right = transform.right;
                        forward.y = 0f;
                        right.y = 0f;
                        forward.Normalize();
                        right.Normalize();
                        desiredMovePos = forward * moveInput.y + right * moveInput.x;
                }
                else
                {
                        // Saat tidak locking on, WASD mengikuti arah kamera
                        Vector3 fowardPos = cameraTransfrom.forward;
                        Vector3 rightPos = cameraTransfrom.right;
                        fowardPos.y = 0;
                        rightPos.y = 0;
                        fowardPos.Normalize();
                        rightPos.Normalize();
                        desiredMovePos = fowardPos * moveInput.y + rightPos * moveInput.x;
                }


                float currentSpeed = isSprinting ? speedRunning : speed;
                if (isLockingOn && isSprinting)
                {
                        currentSpeed = currentSpeed / 3f;  // Hanya bagi 2 saat sprint dan lock on aktif
                }
                Vector3 move = desiredMovePos * currentSpeed;
                if (move != Vector3.zero && !isLockingOn)
                {
                        Quaternion targetLocation = Quaternion.LookRotation(move);
                        transform.rotation = Quaternion.Slerp(transform.rotation, targetLocation, rotationSpeed * Time.deltaTime);
                }

                AnimationHandler();

                if (!IsEffectivelyGrounded)
                {
                        velocity.y += gravity * Time.deltaTime;
                        timeInAir += Time.deltaTime;
                }
                else
                {
                        timeInAir = 0f;
                }
                // Tip-over push: capsule stuck di edge tapi off-balance → dorong keluar
                Vector3 tipPush = Vector3.zero;
                if (ShouldTipOver && !isHanging && !isRolling && !isAttacking)
                {
                        tipPush = GetTipOverDirection() * tipOverPushSpeed;
                }

                Vector3 finalMove = velocity + tipPush;
                if (!rootMotion.IsUsingRootMotion)
                {
                        finalMove += move;
                }

                charCon.Move(finalMove * Time.deltaTime);
        }
        public void AnimationHandler()
        {
                verticalInput = moveInput.y;
                horizontalInput = moveInput.x;

                // Jika tidak dalam keadaan locking on, pergerakan tidak dismooth
                if (isLockingOn)
                {
                        // Smoothing untuk targetSpeed (kecepatan pergerakan karakter) hanya saat locking on
                        float targetSpeed = moveInput.magnitude * (isSprinting ? 1f : 0.5f);
                        AnimationManager.instance.SetFloat("Speed", targetSpeed);

                        // Smoothing untuk input horizontal dan vertikal untuk animasi saat locking on
                        float smoothedHorizontal = Mathf.Lerp(AnimationManager.instance.anim.GetFloat("Horizontal"), horizontalInput, Time.deltaTime * 10f);
                        float smoothedVertical = Mathf.Lerp(AnimationManager.instance.anim.GetFloat("Vertical"), verticalInput, Time.deltaTime * 10f);

                        AnimationManager.instance.SetFloat("Horizontal", smoothedHorizontal);
                        AnimationManager.instance.SetFloat("Vertical", smoothedVertical);
                }
                else
                {
                        // Saat tidak locking on, tidak ada smoothing, gunakan input langsung
                        AnimationManager.instance.SetFloat("Speed", moveInput.magnitude * (isSprinting ? 1f : 0.5f));
                        AnimationManager.instance.SetFloat("Horizontal", horizontalInput);
                        AnimationManager.instance.SetFloat("Vertical", verticalInput);
                }
        }

        private void PlayRoll(RollDirection direction)
        {
                pib.CancelAttackState();
                isRolling = true;
                nextRollTime = Time.time + rollCooldown;

                switch (direction)
                {
                        case RollDirection.Forward:
                                AnimationManager.instance.SetTrigger("RollForward");
                                break;

                        case RollDirection.Back:
                                AnimationManager.instance.SetTrigger("RollBack");
                                break;

                        case RollDirection.Left:
                                AnimationManager.instance.SetTrigger("RollLeft");
                                break;

                        case RollDirection.Right:
                                AnimationManager.instance.SetTrigger("RollRight");
                                break;
                }
        }

        private void EnterHang()
        {
                isHanging = true;
                isClimbingUp = false;
                isCanMove = false;
                hangEnterTime = Time.time;
                velocity = Vector3.zero;
                jumpCount = 0;
                rootMotion.SetRootMotionEnabled(false);
                rootMotion.ResetMultiplier();
                Vector3 targetPos = climbHandler.LedgePoint
                    + climbHandler.LedgeNormal * hangGrabOffset
                    - Vector3.up * hangRootDropOffset;

                charCon.enabled = false;
                transform.position = targetPos;
                charCon.enabled = true;

                transform.rotation = Quaternion.LookRotation(-climbHandler.LedgeNormal);

                AnimationManager.instance.SetTrigger("EnterHang");   // baru — buat masuk state, cuma nembak sekali
                AnimationManager.instance.SetBool("IsHanging", true); // tetep ada — dipake buat exit condition nanti
                AnimationManager.instance.SetBool("Jump", false);
                AnimationManager.instance.SetBool("DoubleJump", false);

        }
        private void HangUpdate()
        {
                if (Time.time - hangEnterTime < hangSettleDelay)
                {
                        AnimationManager.instance.SetFloat("HangHorizontal", 0f);
                        return;
                }
                if (moveInput.y < -0.5f)
                {
                        DropFromHang();
                        return;
                }
                if (moveInput.y > 0.5f && !isClimbingUp)
                {
                        StartClimbUp();
                        return;
                }

                float horizInput = moveInput.x;
                if (Mathf.Abs(horizInput) < 0.1f)
                {
                        AnimationManager.instance.SetFloat("HangHorizontal", 0f);
                        return;
                }

                Vector3 ledgeRight = transform.right;   // FIX Bug 2
                Vector3 candidatePos = transform.position + ledgeRight * horizInput * shimmySpeed * Time.deltaTime;
                float lookAheadOffset = 0.3f;   // lebar bahu karakter kira-kira
                Vector3 probePos = candidatePos + ledgeRight * Mathf.Sign(horizInput) * lookAheadOffset;
                // FIX Bug 1 — probe origin di dekat tinggi ledge, bukan di atas kepala
                Vector3 probeOrigin = new Vector3(
    probePos.x,
    climbHandler.LedgePoint.y - 0.15f,
    probePos.z);


                if (climbHandler.ProbeLedgeFrom(probeOrigin, -climbHandler.LedgeNormal, out _, out Vector3 newNormal))
                {
                        charCon.enabled = false;
                        transform.position = candidatePos;
                        charCon.enabled = true;

                        transform.rotation = Quaternion.LookRotation(-newNormal);
                        AnimationManager.instance.SetFloat("HangHorizontal", horizInput);
                }
                else
                {
                        AnimationManager.instance.SetFloat("HangHorizontal", 0f);
                }
        }

        private void StartClimbUp()
        {
                isClimbingUp = true;
                playerInput.Player.Jump.Disable();
                playerInput.Player.Move.Disable();
                moveInput = Vector2.zero;
                AnimationManager.instance.SetTrigger("ClimbUp");
                if (climbUpRoutine != null) StopCoroutine(climbUpRoutine);
                //rootMotion.SetRootMotionEnabled(true);
                //rootMotion.SetMultiplier(climbUpMotionMultiplier);
                climbUpRoutine = StartCoroutine(ClimbUpRoutine());
        }
        private void DropFromHang()
        {
                isHanging = false;
                isClimbingUp = false;
                isCanMove = false;
                canJump = false;
                rootMotion.SetRootMotionEnabled(false);   // ← tambahin, matiin root motion
                rootMotion.ResetMultiplier();
                // dorong dikit ke belakang biar gak langsung re-grab ledge yang sama
                Vector3 dropOffset = climbHandler.LedgeNormal * 0.5f + Vector3.down * 0.3f;
                charCon.enabled = false;
                transform.position += dropOffset;
                charCon.enabled = true;
                Debug.Log($"[DROP] called at {Time.time}");
                velocity.y = -2f;   // dorong turun, biar jatuh
                nextHangTime = Time.time;   // ← INI YANG PENTING
                jumpCount = 1;                    // opsional: masih boleh double jump waktu jatuh
                Debug.Log($"[DROP] nextHangTime={nextHangTime}, canRegrabAt={nextHangTime + hangReGrabCooldown}");
                AnimationManager.instance.SetBool("IsHanging", false);
                AnimationManager.instance.anim.ResetTrigger("EnterHang");
                // trigger animasi drop kalau ada, misal:
                AnimationManager.instance.SetTrigger("HangDrop");
                allowFallCheckTime = Time.time + postDropFallDelay;
                StartCoroutine(EnableMoveAfterDrop(0.4f));
                StartCoroutine(EnableJumpAfterDrop(0.7f));
        }
        private IEnumerator EnableMoveAfterDrop(float delay)
        {
                yield return new WaitForSeconds(delay);
                isCanMove = true;
        }
        private IEnumerator EnableJumpAfterDrop(float delay)
        {
                yield return new WaitForSeconds(delay);
                canJump = true;
        }
        private IEnumerator ClimbUpRoutine()
        {
                charCon.enabled = false;

                Vector3 startPos = transform.position;
                Vector3 midPoint = new Vector3(startPos.x, climbHandler.LedgePoint.y, startPos.z);
                Vector3 endPos = climbHandler.StandPoint;

                // Koreksi ketinggian endPos SEBELUM lerp jalan, biar udah nyatu di trajectory,
                // gak perlu snap keras di akhir.
                Vector3 groundCheckOrigin = endPos + Vector3.up * 0.5f;
                if (Physics.Raycast(groundCheckOrigin, Vector3.down, out RaycastHit hit, 2f))
                {
                        endPos.y = hit.point.y;
                }

                float phase1Duration = climbUpDuration * 0.6f;
                float phase2Duration = climbUpDuration * 0.4f;
                float elapsed = 0f;

                while (elapsed < phase1Duration)
                {
                        elapsed += Time.deltaTime;
                        float t = Mathf.Clamp01(elapsed / phase1Duration);
                        transform.position = Vector3.Lerp(startPos, midPoint, t);
                        yield return null;
                }
                transform.position = midPoint;

                elapsed = 0f;
                while (elapsed < phase2Duration)
                {
                        elapsed += Time.deltaTime;
                        float t = Mathf.Clamp01(elapsed / phase2Duration);
                        transform.position = Vector3.Lerp(midPoint, endPos, t);
                        yield return null;
                }

                transform.position = endPos;
                charCon.enabled = true;
                FinishClimbUp();
        }
        public void ExitHang()
        {
                if (!isClimbingUp) return;

                if (climbUpRoutine != null)
                {
                        StopCoroutine(climbUpRoutine);
                        climbUpRoutine = null;
                }

                charCon.enabled = false;
                transform.position = climbHandler.StandPoint;
                charCon.enabled = true;
                FinishClimbUp();
        }

        private void FinishClimbUp()
        {
                isHanging = false;
                isClimbingUp = false;
                isCanMove = true;
                velocity.y = groundedGravity;
                rootMotion.SetRootMotionEnabled(false);
                rootMotion.ResetMultiplier();
                AnimationManager.instance.SetBool("IsHanging", false);
                StartCoroutine(ReEnableInputAfter(0.35f));

        }
        private IEnumerator ReEnableInputAfter(float delay)
        {
                yield return new WaitForSeconds(delay / 2f);
                playerInput.Player.Move.Enable();
                yield return new WaitForSeconds(delay / 2f);
                playerInput.Player.Jump.Enable();
        }
        private void SnapToGround()
        {
                charCon.enabled = false;

                Vector3 rayOrigin = transform.position + Vector3.up * 0.3f;
                if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 1f))
                {
                        transform.position = new Vector3(transform.position.x, hit.point.y, transform.position.z);
                }

                charCon.enabled = true;
        }
        public void LockMovement(bool lockState)
        {
                isCanMove = lockState;
        }
        public void RollFinished()
        {
                isRolling = false;
        }
        public void CancelRollState()
        {
                isRolling = false;
                isCanMove = true;
                if (rootMotion != null) rootMotion.SetRootMotionEnabled(false);
        }

        bool IsEffectivelyGrounded => charCon.isGrounded;
        bool ShouldTipOver => charCon.isGrounded && !IsBalancedOnGround();
        public bool IsInAir => !charCon.isGrounded && Time.time - lastGroundedTime > airCoyoteTime;
        bool IsBalancedOnGround()
        {
                // Multi-raycast: cek center + 4 sisi biar toleran ke pivot yg off-center
                float castRadius = 0.25f;
                Vector3 originBase = transform.position + Vector3.up * 1f;
                Vector3[] offsets = {
        Vector3.zero,
        Vector3.forward * castRadius,
        Vector3.back * castRadius,
        Vector3.left * castRadius,
        Vector3.right * castRadius
    };

                int hitCount = 0;
                foreach (var offset in offsets)
                {
                        if (Physics.Raycast(originBase + offset, Vector3.down, 2f, groundMask))
                                hitCount++;
                }

                // Balanced kalau minimal 3 dari 5 titik hit ground (mayoritas body di atas platform)
                return hitCount >= 3;
        }
        Vector3 GetTipOverDirection()
        {
                // Probe 8 arah horizontal — cari arah yg TIDAK ada ground di bawahnya
                float probeDist = 0.5f;
                Vector3 emptySum = Vector3.zero;
                int emptyCount = 0;

                for (int i = 0; i < 8; i++)
                {
                        float angle = i * 45f * Mathf.Deg2Rad;
                        Vector3 dir = new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle));
                        Vector3 probeOrigin = transform.position + dir * probeDist + Vector3.up * 1f;

                        // Ga ada ground di arah ini → tambahin ke arah "jatuh"
                        if (!Physics.Raycast(probeOrigin, Vector3.down, 2f, groundMask))
                        {
                                emptySum += dir;
                                emptyCount++;
                        }
                }

                // Ada arah kosong → dorong ke situ
                if (emptyCount > 0) return emptySum.normalized;

                // Fallback 1: momentum (kalau semua sisi ada ground tapi center miss — kasus rare)
                Vector3 vel = charCon.velocity;
                vel.y = 0;
                if (vel.sqrMagnitude > 0.1f) return vel.normalized;

                // Fallback 2: facing
                Vector3 fwd = transform.forward;
                fwd.y = 0;
                return fwd.normalized;
        }
        void OnDrawGizmos()
        {
                if (charCon == null) return;
                Gizmos.color = charCon.isGrounded ? Color.green : Color.red;
                Gizmos.DrawWireSphere(transform.position, 0.3f);

                if (!Application.isPlaying) return;

                // Visualisasi center-of-mass check
                Vector3 checkPos = transform.position - transform.forward * 0.1f;
                Vector3 origin = checkPos + Vector3.up * 1f;
                Gizmos.color = IsBalancedOnGround() ? Color.cyan : Color.magenta;
                Gizmos.DrawLine(origin, origin + Vector3.down * 2f);
                Gizmos.DrawWireSphere(origin + Vector3.down * 2f, 0.1f);
        }
}
