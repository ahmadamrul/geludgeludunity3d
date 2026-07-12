
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum AttackType { combo1, combo2, combo3, combo4 }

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

    private void Awake()
    {
        playerInput = new InputSystem_Actions();
        animator = GetComponentInChildren<Animator>();
        charHandler = GetComponent<CharacterHandler>();
        if (swordHitHandler == null) { swordHitHandler = GetComponentInChildren<SwordHitHandler>(); }
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
        playerInput.Player.Attack.performed += OnAttack;
        playerInput.Player.EquipWeapon.performed += OnEquipWeapon;
        playerInput.Player.Blocking.started += OnParryStart; // Deteksi saat tombol ditekan
        playerInput.Player.Blocking.canceled += OnParryEnd; // Deteksi saat tombol dilepas
    }

    private void OnDisable()
    {
        playerInput.Player.Attack.performed -= OnAttack;
        playerInput.Player.EquipWeapon.performed -= OnEquipWeapon;
        playerInput.Player.Blocking.started -= OnParryStart;
        playerInput.Player.Blocking.canceled -= OnParryEnd;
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
        Debug.Log(" Locking On Enemy");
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

    private void OnAttack(InputAction.CallbackContext context)
    {
        Debug.Log("Attack");

        Debug.Log($"isAttacking = {charHandler.isAttacking}");
        Debug.Log($"comboWindow = {comboWindow}");

        if (charHandler.isAttacking)
        {
            Debug.Log("Masuk isAttacking");

            if (comboWindow)
            {
                Debug.Log("Masuk comboWindow");

                attackBuffered = true;

                Debug.Log($"attackBuffered = {attackBuffered}");
            }

            return;
        }

        PerformCombo();
    }

    private void PerformCombo()
    {
        charHandler.canJump = false;
        charHandler.isAttacking = true;
        lastAttackTime = Time.time;
        if (isParrying)
        {
            isParrying = false;
            charHandler.isBlocking = false;
        }
        if (!isComboing)
        {
            isComboing = true;
            comboStep = 1;
            PlayComboAnimation(comboStep);
        }
        else if (canAttack)
        {
            comboStep++;

            if (comboStep > 4)
            {
                ResetCombo();
                return;
            }

            PlayComboAnimation(comboStep);
        }
    }

    private void PlayComboAnimation(int step)
    {
        canAttack = false;

        // Hentikan animasi lama dengan memaksa restart state
        animator.ResetTrigger("Combo1");
        animator.ResetTrigger("Combo2");
        animator.ResetTrigger("Combo3");
        animator.ResetTrigger("Combo4");

        // Lalu jalankan animasi combo sesuai step
        switch (step)
        {
            case 1:
                animator.SetTrigger("Combo1");
                break;
            case 2:
                animator.SetTrigger("Combo2");
                break;
            case 3:
                animator.SetTrigger("Combo3");
                break;
            case 4:
                animator.SetTrigger("Combo4");
                break;
        }
    }

    public void OpenComboWindow()
    {
        comboWindow = true;
        Debug.Log("Combo window opened");
    }

    public void CloseComboWindow()
    {
        comboWindow = false;
        Debug.Log("Combo window Close");

    }
    public void OnAnimationEnd()
    {
        Debug.Log("Animation End");
        if (attackBuffered)
        {
            attackBuffered = false;

            comboStep++;
            Debug.Log($"Play Combo {comboStep}");
            if (comboStep > 4)
            {
                ResetCombo();
                return;
            }

            PlayComboAnimation(comboStep);
        }
        else
        {
            ResetCombo();
        }
    }

    public void SetAttackingFalse()
    {
        charHandler.isAttacking = false;
    }

    private void ResetCombo()
    {
        isComboing = false;
        canAttack = true;
        comboStep = 0;
    }

    public void SetAttackTypeCombo1()
    {
        if (swordHitHandler != null) { swordHitHandler.attackType = AttackType.combo1; }
    }

    public void SetAttackTypeCombo2()
    {
        if (swordHitHandler != null) { swordHitHandler.attackType = AttackType.combo2; }
    }

    public void SetAttackTypeCombo3()
    {
        if (swordHitHandler != null) { swordHitHandler.attackType = AttackType.combo3; }
    }
    public void SetAttackTypeCombo4()
    {
        if (swordHitHandler != null) { swordHitHandler.attackType = AttackType.combo4; }
    }

    public void EnableCollChild()
    {
        if (swordHitHandler != null)
        {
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
}
