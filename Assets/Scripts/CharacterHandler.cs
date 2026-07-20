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
        [SerializeField] float speed;
        [SerializeField] float speedRunning = 5f;
        [SerializeField] float maxJumpHeight;
        [SerializeField] float maxJumpTime = 0.5f; // Durasi maksimum lompatan dalam detik
        [SerializeField] float initialJumpVelocity;
        [SerializeField] float gravity = -9.81f;
        [SerializeField] float groundedGravity = -0.05f;
        [SerializeField] float rotationSpeed = 10f;
        [SerializeField] private AnimationRootMotion rootMotion;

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
        [SerializeField] private float jumpCooldown = 1.0f; // Durasi cooldown dalam detik
        [SerializeField] private float lastJumpTime;

        [Header("Roll")]
        [SerializeField] private float rollSpeed = 10f; // Durasi cooldown dalam detik
        [SerializeField] private bool isRolling;
        [SerializeField] private float rollTime;
        public bool isSwordEquipped = false;
        public bool isLockingOn = false;

        [SerializeField] private float verticalInput;
        [SerializeField] private float horizontalInput;



        void Awake()
        {
                playerInput = new InputSystem_Actions();
                charCon = GetComponent<CharacterController>();
                rootMotion = GetComponentInChildren<AnimationRootMotion>();
                Cursor.lockState = CursorLockMode.Locked;
                SetupJumpVariables();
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

                if (!canJump)
                        return;

                // Kalau pedang belum keluar, tetap pakai jump biasa
                if (!isSwordEquipped)
                {
                        if (charCon.isGrounded)
                        {
                                velocity.y = initialJumpVelocity;
                                AnimationManager.instance.SetBool("Jump", true);
                                lastJumpTime = Time.time;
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
                return !isRolling
                    && isCanMove
                    && charCon.isGrounded
                    && Time.time - lastJumpTime >= jumpCooldown;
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
                lastJumpTime = Time.time;
                isRolling = false;
        }
        void Update()
        {
                if (!isCanMove)
                {
                        AnimationManager.instance.SetFloat("Speed", 0);
                        return; // Kunci pergerakan jika isCanMove false
                }

                if (charCon.isGrounded && velocity.y < 0)
                {
                        velocity.y = -2f; // Reset gravity effect when grounded
                        AnimationManager.instance.SetBool("Jump", false);
                }
                if (isAttacking || isBlocking)
                {
                        return;
                }

                // if (isLockingOn)
                // {
                //     // Batasi pergerakan horizontal hanya saat bergerak maju (W)
                //     if (moveInput.y > 0) // Hanya saat bergerak maju
                //     {
                //         moveInput.x = Mathf.Clamp(moveInput.x, -0.35f, 0.35f); // Batasi input X di rentang -0.2 hingga 0.2 saat maju
                //         Debug.Log(moveInput.x);
                //     }
                // }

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

                if (!charCon.isGrounded)
                {
                        velocity.y += gravity * Time.deltaTime;
                }

                Vector3 finalMove = velocity;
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
                isRolling = true;
                lastJumpTime = Time.time;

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
                if (rootMotion != null) rootMotion.SetRootMotionEnabled(false);
        }
}
