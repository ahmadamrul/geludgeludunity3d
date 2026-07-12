using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    private PlayerInputBattle parentScript;
    private CharacterHandler characterHandler;
    void Start()
    {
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

    public void ChildSetAttackTypeCombo1()
    {
        if (parentScript != null)
        {
            parentScript.SetAttackTypeCombo1();
        }
    }
    public void ChildSetAttackTypeCombo2()
    {
        if (parentScript != null)
        {
            parentScript.SetAttackTypeCombo2();
        }
    }
    public void ChildSetAttackTypeCombo3()
    {
        if (parentScript != null)
        {
            parentScript.SetAttackTypeCombo3();
        }
    }
    public void ChildSetAttackTypeCombo4()
    {
        if (parentScript != null)
        {
            parentScript.SetAttackTypeCombo4();
        }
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
}
