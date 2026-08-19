
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum AttackType { combo1, combo2, combo3, combo4, charged }

public class PlayerInputBattle : MonoBehaviour
{
    public GameObject mainSword;
    public GameObject swordInSheath;
    public SwordHitHandler swordHitHandler;
    CharacterHandler charHandler;
    [SerializeField] private int comboStep = 0;
    [SerializeField] private float lastAttackTime; // Menyimpan waktu serangan terakhir
    [SerializeField] private float comboTimeout = 1.5f; // Waktu reset combo jika pemain tidak menyerang
    private bool isComboing = false;
    public bool canAttack = true; // Menentukan apakah pemain dapat menyerang
    [SerializeField] public bool isSwordEquipped = false;
    [SerializeField] public bool isLockingOn = false;

    [SerializeField] InputSystem_Actions playerInput;

    public bool isUsingSkill = false;
    public GameObject swordVfx;
    private Animator animator;
    private bool comboWindow;
    private bool attackBuffered;
    private int comboIndex;

    [Header("Sword")]
    [SerializeField] private Transform handPosition;
    [SerializeField] private Transform backPosition;
    [SerializeField] private GameObject sword;

    [Header("Parry")]
    [SerializeField] private bool isParrying = false;
    [SerializeField] private float parryDuration = 2f;
    [SerializeField] private float parryCooldown = 5f;
    [SerializeField] private bool canParry = true;
    private Coroutine parryCoroutine = null;

    [Header("Soft Lock")]
    [SerializeField] private float softLockRange = 3f;
    [SerializeField] private LayerMask enemyLayer;

    public float damageMultiplier = 1f;
    private Coroutine buffCoroutine;
    [SerializeField] private PlayerStats playerStats;
    [Header("Combo Cooldown")]
    [SerializeField] private float combo4Cooldown = 1f;

    [Header("Charged Attack")]
    [SerializeField] private float chargeThreshold = 0.4f;
    private float attackHoldStart;
    private bool attackHeld;
    private bool comboJustFinished = false;
    private void Awake()
    {
        playerInput = new InputSystem_Actions();
        animator = GetComponentInChildren<Animator>();
        charHandler = GetComponent<CharacterHandler>();
        if (swordHitHandler == null) { swordHitHandler = GetComponentInChildren<SwordHitHandler>(); }
        if (playerStats == null) playerStats = GetComponent<PlayerStats>();
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
        //playerInput.Player.Attack.performed += OnAttack;
        playerInput.Player.EquipWeapon.performed += OnEquipWeapon;
        playerInput.Player.Blocking.started += OnParryStart; // Deteksi saat tombol ditekan
        playerInput.Player.Blocking.canceled += OnParryEnd; // Deteksi saat tombol dilepas
        playerInput.Player.Attack.started += OnAttackStarted;
        playerInput.Player.Attack.canceled += OnAttackReleased;
    }


    private void OnDisable()
    {
        playerInput.Player.Attack.performed -= OnAttack;
        playerInput.Player.EquipWeapon.performed -= OnEquipWeapon;
        playerInput.Player.Blocking.started -= OnParryStart;
        playerInput.Player.Blocking.canceled -= OnParryEnd;
        playerInput.Player.Attack.started -= OnAttackStarted;
        playerInput.Player.Attack.canceled -= OnAttackReleased;
        playerInput.Player.Disable();
    }

    private void OnParryStart(InputAction.CallbackContext context)
    {
        if (canParry && parryCoroutine == null && charHandler.charCon.isGrounded && !charHandler.isAttacking && isSwordEquipped)
        {
            parryCoroutine = StartCoroutine(ParryCoroutine());
        }
    }

    private void OnParryEnd(InputAction.CallbackContext context)
    {
        if (isParrying)
        {
            StopParryAction(); // Hentikan parry jika tombol dilepas
        }
    }

    private IEnumerator ParryCoroutine()
    {
        isParrying = true;
        charHandler.isBlocking = true;
        canParry = false;
        animator.SetBool("IsBlocking", true);
        animator.SetTrigger("IsParry");
        //Debug.Log("Parrying started");

        yield return new WaitForSeconds(parryDuration);

        StopParryAction();
    }

    private void StopParryAction()
    {
        if (parryCoroutine != null)
        {
            StopCoroutine(parryCoroutine);
            parryCoroutine = null;
        }
        charHandler.isBlocking = false;
        isParrying = false;
        animator.SetBool("IsBlocking", false);
        //Debug.Log("Parrying ended");

        StartCoroutine(ParryCooldownCoroutine());
    }

    private IEnumerator ParryCooldownCoroutine()
    {
        yield return new WaitForSeconds(parryCooldown);
        canParry = true;
        //Debug.Log("Parry cooldown ended");
    }

    private void Update()
    {
        // Cek apakah combo harus direset karena timeout
        if (isComboing && Time.time - lastAttackTime > comboTimeout)
        {
            ResetCombo();
        }
    }

    private void OnEquipWeapon(InputAction.CallbackContext context)
    {
        ToggleSwordState();
    }

    private void ToggleSwordState()
    {
        if (!charHandler.charCon.isGrounded || charHandler.isAttacking || isUsingSkill)
        {
            return;
        }

        if (!isSwordEquipped)
        {
            EquipSword();
        }
        else
        {
            UnequipSword();
        }
    }

    private void EquipSword()
    {
        isSwordEquipped = true;
        charHandler.isSwordEquipped = true;
        animator.SetBool("IsSwordEquipped", true);
        animator.SetTrigger("DrawSword");
    }

    private void UnequipSword()
    {
        isSwordEquipped = false;
        charHandler.isSwordEquipped = false;
        animator.SetBool("IsSwordEquipped", false);
        animator.SetTrigger("SheatheSword");
    }

    public void isLockingOnEnemy()
    {
        isLockingOn = true;
        charHandler.isLockingOn = true;
        charHandler.isSwordEquipped = true;
        // Debug.Log(" Locking On Enemy");
        animator.SetBool("IsLockingOn", true);
    }

    public void NotLockingOnEnemy()
    {
        isLockingOn = false;
        charHandler.isLockingOn = false;
        charHandler.isSwordEquipped = true;
        animator.SetBool("IsLockingOn", false);
        Debug.Log("Not Locking On Enemy");
    }

    public void TriggerDrawSword()
    {
        mainSword.SetActive(true);
        swordInSheath.SetActive(false);
        isSwordEquipped = true;
        charHandler.isSwordEquipped = true;
    }

    public void TriggerSheatheSword()
    {
        mainSword.SetActive(false);
        swordInSheath.SetActive(true);
        isSwordEquipped = false;
        charHandler.isSwordEquipped = false;
    }
    private void OnAttackStarted(InputAction.CallbackContext ctx)
    {
        attackHoldStart = Time.time;
        attackHeld = true;
    }

    private void OnAttackReleased(InputAction.CallbackContext ctx)
    {
        if (!attackHeld) return;
        attackHeld = false;
        float held = Time.time - attackHoldStart;

        if (held >= chargeThreshold)
            PerformChargedAttack();
        else
            OnAttack(ctx);   // logic tap yang lama
    }
    private void PerformChargedAttack()
    {
        if (!isSwordEquipped) return;
        if (charHandler.IsRolling) return;
        if (!canAttack) return;

        // Cancel combo yang lagi jalan (kalau ada)
        if (isComboing)
        {
            isComboing = false;
            comboStep = 0;
            attackBuffered = false;
            comboWindow = false;
            animator.SetInteger("ComboIndex", 0);
        }

        charHandler.CancelRollState();
        TryFaceNearestEnemy();

        charHandler.canJump = false;
        charHandler.isAttacking = true;
        canAttack = false;

        if (isParrying)
        {
            isParrying = false;
            charHandler.isBlocking = false;
        }

        animator.SetTrigger("ChargedAttack");
    }
    private void OnAttack(InputAction.CallbackContext context)
    {

        if (!isSwordEquipped) return;
        if (charHandler.IsRolling) return;

        if (charHandler.isAttacking)
        {
            if (comboWindow)
            {
                AdvanceCombo();
            }
            else
            {
                attackBuffered = true;
            }

            return;
        }
        if (!canAttack) return;
        PerformCombo();
    }

    private void PerformCombo()
    {

        charHandler.CancelRollState();

        TryFaceNearestEnemy();
        charHandler.canJump = false;
        charHandler.isAttacking = true;
        lastAttackTime = Time.time;
        if (isParrying)
        {
            isParrying = false;
            charHandler.isBlocking = false;
        }
        isComboing = true;
        comboStep = 1;
        PlayComboAnimation(comboStep);
    }
    private void AdvanceCombo()
    {
        TryFaceNearestEnemy();
        comboWindow = false;        // tutup window: 1 input = 1 lanjut
        comboStep++;

        if (comboStep > 4) //GANEMU COMBO 5 YANG PAS
        {
            comboJustFinished = true;
            ResetCombo();
            return;
        }

        lastAttackTime = Time.time;
        PlayComboAnimation(comboStep);
    }
    private void PlayComboAnimation(int step)
    {
        canAttack = false;

        // Hentikan animasi lama dengan memaksa restart state
        animator.SetInteger("ComboIndex", step);
    }

    public void OpenComboWindow()
    {
        comboWindow = true;
        if (attackBuffered)
        {
            attackBuffered = false;
            AdvanceCombo();
        }
    }

    public void CloseComboWindow()
    {
        comboWindow = false;
        // Debug.Log("Combo window Close");

    }
    public void OnAnimationEnd()
    {
        ResetCombo();
    }

    public void SetAttackingFalse()
    {
        charHandler.isAttacking = false;
    }

    private void ResetCombo()
    {
        isComboing = false;
        comboStep = 0;
        attackBuffered = false;
        animator.SetInteger("ComboIndex", 0);

        if (comboJustFinished)
        {
            comboJustFinished = false;
            StartCoroutine(ComboCooldownCoroutine());
        }
        else
        {
            canAttack = true;
        }
    }

    private IEnumerator ComboCooldownCoroutine()
    {
        canAttack = false;
        yield return new WaitForSeconds(combo4Cooldown);
        canAttack = true;
    }

    public void CancelAttackState()
    {
        charHandler.isAttacking = false;
        charHandler.LockMovement(true);
        isUsingSkill = false;
        isComboing = false;
        comboWindow = false;
        attackBuffered = false;
        canAttack = true;
        comboStep = 0;
        if (swordHitHandler != null)
        {
            swordHitHandler.SetCollOff();
            //swordHitHandler.SetBigCollOff(); //gatau kepake apa ga nanti
        }
        var rm = GetComponentInChildren<AnimationRootMotion>();
        if (rm != null)
        {
            rm.SetRootMotionEnabled(false);
            rm.ResetMultiplier();
        }
        ResetJump();
        DisableSwordVfx();
        animator.SetInteger("ComboIndex", 0);
    }
    public void EnableCollChild()
    {
        if (swordHitHandler != null)
        {
            if (comboStep == 0)  // charged attack
                swordHitHandler.attackType = AttackType.charged;
            else
                swordHitHandler.attackType = (AttackType)(comboStep - 1);
            swordHitHandler.SetCollOn();
        }
    }

    public void DisableCollChild()
    {
        if (swordHitHandler != null)
        {
            swordHitHandler.SetCollOff();
        }
    }
    public void EnableBigCollChild()
    {
        if (swordHitHandler != null)
        {
            swordHitHandler.SetBigCollOn();
        }
    }

    public void DisableBigCollChild()
    {
        if (swordHitHandler != null)
        {
            swordHitHandler.SetBigCollOff();
        }
    }
    public void EnableSwordVfx()
    {
        if (swordVfx != null)
        {
            swordVfx.SetActive(true);
        }
    }
    public void DisableSwordVfx()
    {
        if (swordVfx != null)
        {
            swordVfx.SetActive(false);
        }
    }

    public void DisableJump()
    {
        charHandler.canJump = false;
    }
    public void ResetJump()
    {
        charHandler.canJump = true;
    }

    public int GetComboStep()
    {
        return comboStep;
    }
    private void TryFaceNearestEnemy()
    {
        if (isLockingOn) return; // hard-lock lagi aktif, biarkan LockTarget yang urus

        Collider[] hits = Physics.OverlapSphere(transform.position, softLockRange, enemyLayer);
        if (hits.Length == 0) return;

        Transform nearest = null;
        float bestDist = float.MaxValue;
        foreach (var col in hits)
        {
            float d = Vector3.Distance(transform.position, col.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                nearest = col.transform;
            }
        }

        if (nearest == null) return;

        Vector3 dir = nearest.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;

        transform.rotation = Quaternion.LookRotation(dir);
    }
    public void ActivateDodgeBuff(float multiplier, float duration)
    {
        if (buffCoroutine != null) StopCoroutine(buffCoroutine);
        buffCoroutine = StartCoroutine(DodgeBuffCoroutine(multiplier, duration));
    }

    private IEnumerator DodgeBuffCoroutine(float multiplier, float duration)
    {
        damageMultiplier = multiplier;
        yield return new WaitForSeconds(duration); // bukan Realtime, biar ikut kerasa slow-mo juga
        damageMultiplier = 1f;
    }
}
