using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkillHandler : MonoBehaviour
{
    CharacterHandler charHandler;
    PlayerInputBattle playerInputBattle;
    [SerializeField] InputSystem_Actions playerInput;
    public SwordHitHandler swordHitHandler;


    [SerializeField] private float lastSkill1Time;
    [SerializeField] private float lastSkill2Time; // Durasi cooldown untuk setiap skill 
    [SerializeField] private float lastSkill3Time;
    [SerializeField] private float lastSkill4Time; // Durasi cooldown untuk setiap skill    
    [SerializeField] private float lastSkill5Time;
    public float skill1Cooldown = 5f;
    public float skill2Cooldown = 7f;
    public float skill3Cooldown = 2f;
    public float skill4Cooldown = 2f;
    public float skill5Cooldown = 2f;

    public bool usingSkill;
    private void Awake()
    {
        playerInput = new InputSystem_Actions();
        charHandler = GetComponent<CharacterHandler>();
        if (swordHitHandler == null) { swordHitHandler = GetComponentInChildren<SwordHitHandler>(); }
        playerInputBattle = GetComponent<PlayerInputBattle>();
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
        playerInput.Player.Skill1.performed += OnSkill1;
        playerInput.Player.Skill2.performed += OnSkill2;
        playerInput.Player.Skill3.performed += OnSkill3;
        playerInput.Player.Skill4.performed += OnSkill4;
        playerInput.Player.Skill5.performed += OnSkill5;
    }

    private void OnDisable()
    {
        playerInput.Player.Skill1.started -= OnSkill1;
        playerInput.Player.Skill2.canceled -= OnSkill2;
        playerInput.Player.Skill3.started -= OnSkill3;
        playerInput.Player.Skill4.canceled -= OnSkill4;
        playerInput.Player.Skill5.started -= OnSkill5;
        playerInput.Player.Disable();
    }


    private void OnSkill1(InputAction.CallbackContext context)
    {
        if (!usingSkill && context.performed && playerInputBattle.canAttack && charHandler.charCon.isGrounded && playerInputBattle.isSwordEquipped && Time.time - lastSkill1Time >= skill1Cooldown)
        {
            StartCoroutine(PerformSkill1());
        }
    }
    private void OnSkill2(InputAction.CallbackContext context)
    {
        if (!usingSkill && context.performed && playerInputBattle.canAttack && charHandler.charCon.isGrounded && playerInputBattle.isSwordEquipped && Time.time - lastSkill2Time >= skill2Cooldown)
        {
            StartCoroutine(PerformSkill2());
        }
    }
    private void OnSkill3(InputAction.CallbackContext context)
    {
        if (!usingSkill && context.performed && playerInputBattle.canAttack && charHandler.charCon.isGrounded && playerInputBattle.isSwordEquipped && Time.time - lastSkill3Time >= skill3Cooldown)
        {
            StartCoroutine(PerformSkill3());
        }
    }

    private void OnSkill4(InputAction.CallbackContext context)
    {
        if (!usingSkill && context.performed && playerInputBattle.canAttack && charHandler.charCon.isGrounded && playerInputBattle.isSwordEquipped && Time.time - lastSkill4Time >= skill4Cooldown)
        {
            StartCoroutine(PerformSkill4());
        }
    }

    private void OnSkill5(InputAction.CallbackContext context)
    {
        if (!usingSkill && context.performed && playerInputBattle.canAttack && charHandler.charCon.isGrounded && playerInputBattle.isSwordEquipped && Time.time - lastSkill5Time >= skill5Cooldown)
        {
            StartCoroutine(PerformSkill5());
        }
    }


    IEnumerator PerformSkill1()
    {
        usingSkill = true;
        playerInputBattle.isUsingSkill = usingSkill;
        lastSkill1Time = Time.time;
        AnimationManager.instance.anim.SetTrigger("Skill1");
        float animPlay = AnimationManager.instance.anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animPlay);
        usingSkill = false;
        playerInputBattle.isUsingSkill = usingSkill;
    }
    IEnumerator PerformSkill2()
    {
        usingSkill = true;
        playerInputBattle.isUsingSkill = usingSkill;
        lastSkill2Time = Time.time;
        AnimationManager.instance.anim.SetTrigger("Skill2");
        float animPlay = AnimationManager.instance.anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animPlay);
        usingSkill = false;
        playerInputBattle.isUsingSkill = usingSkill;
    }
    IEnumerator PerformSkill3()
    {
        usingSkill = true;
        playerInputBattle.isUsingSkill = usingSkill;
        lastSkill3Time = Time.time;
        AnimationManager.instance.anim.SetTrigger("Skill3");
        float animPlay = AnimationManager.instance.anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animPlay);
        usingSkill = false;
        playerInputBattle.isUsingSkill = usingSkill;
    }
    IEnumerator PerformSkill4()
    {
        usingSkill = true;
        playerInputBattle.isUsingSkill = usingSkill;
        lastSkill4Time = Time.time;
        AnimationManager.instance.anim.SetTrigger("Skill4");
        float animPlay = AnimationManager.instance.anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animPlay);
        usingSkill = false;
        playerInputBattle.isUsingSkill = usingSkill;
    }
    IEnumerator PerformSkill5()
    {
        usingSkill = true;
        playerInputBattle.isUsingSkill = usingSkill;
        lastSkill5Time = Time.time;
        AnimationManager.instance.anim.SetTrigger("Skill5");
        float animPlay = AnimationManager.instance.anim.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animPlay);
        usingSkill = false;
        playerInputBattle.isUsingSkill = usingSkill;
    }
}
