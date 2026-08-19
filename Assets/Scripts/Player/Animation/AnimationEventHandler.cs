using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    private PlayerInputBattle parentScript;
    private CharacterHandler characterHandler;
    private AnimationRootMotion rootMotion;
    [SerializeField] private SwordTrailControl swordTrail;
    [SerializeField] private MultiPointTrail swordRibbon;
    void Start()
    {
        rootMotion = GetComponentInParent<AnimationRootMotion>();
        characterHandler = GetComponentInParent<CharacterHandler>();
        parentScript = GetComponentInParent<PlayerInputBattle>(); // Ambil referensi ke parent script 
    }
    public void OnAnimationEndChild()
    {
        if (parentScript != null)
        {
            parentScript.OnAnimationEnd();
        }
    }
    public void SetFalseChild()
    {
        parentScript.SetAttackingFalse();
    }
    public void OpenComboWindow()
    {
        parentScript.OpenComboWindow();
    }

    public void CloseComboWindow()
    {
        parentScript.CloseComboWindow();
    }
    public void ChildEnableCollChild()
    {
        if (parentScript != null)
        {
            parentScript.EnableCollChild();
        }
    }
    public void ChildDisableCollChild()
    {
        if (parentScript != null)
        {
            parentScript.DisableCollChild();
        }
    }

    public void ChildEnableNigCollChild()
    {
        if (parentScript != null)
        {
            parentScript.EnableBigCollChild();
        }
    }
    public void ChildDisableBigCollChild()
    {
        if (parentScript != null)
        {
            parentScript.DisableBigCollChild();
        }
    }

    public void ChildTriggerSheatheSword()
    {
        parentScript.TriggerSheatheSword();
    }
    public void ChildTriggerDrawtheSword()
    {
        parentScript.TriggerDrawSword();
    }

    public void EnableCanMove()
    {
        characterHandler.LockMovement(true);
    }
    public void DisableCanMove()
    {
        characterHandler.LockMovement(false);
    }
    public void EnableSwordVfx()
    {
        parentScript.EnableSwordVfx();
    }
    public void DisableSwordVfx()
    {
        parentScript.DisableSwordVfx();
    }
    public void DisableJump()
    {
        parentScript.DisableJump();

    }
    public void ResetJump()
    {
        parentScript.ResetJump();
    }

    public void EnableRootMotion(float multiplier)
    {
        rootMotion.SetRootMotionEnabled(true);
        rootMotion.SetMultiplier(multiplier);
    }

    public void DisableRootMotion()
    {
        rootMotion.SetRootMotionEnabled(false);
    }
    public void RollStart(float multiplier)
    {
        rootMotion.SetMultiplier(multiplier);
        rootMotion.SetRootMotionEnabled(true);
    }


    public void RollEnd()
    {
        //Debug.Log("ROLL END EVENT");
        rootMotion.SetRootMotionEnabled(false);
        rootMotion.ResetMultiplier();

        characterHandler.LockMovement(true);
        characterHandler.RollFinished();
    }

    void DoShake(float force)
    {
        if (CameraShakeHandler.Instance != null)
            CameraShakeHandler.Instance.Shake(force);
    }

    public void SuperLightAttackShake() => DoShake(0.05f);
    public void LightAttackShake() => DoShake(0.2f);
    public void HeavyAttackShake() => DoShake(0.7f);
    public void BossAttackShake() => DoShake(1.5f);
    public void EnableSwordTrail() => swordRibbon?.EnableTrail();
    public void DisableSwordTrail() => swordRibbon?.DisableTrail();
    public void TriggerDodgeIFrame(float duration)
    {
        characterHandler.GetComponent<PlayerStats>().SetInvulnerable(duration);
    }
}
