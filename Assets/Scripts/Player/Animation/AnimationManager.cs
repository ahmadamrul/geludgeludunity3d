using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    public static AnimationManager instance;
    public Animator anim;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        anim = GetComponent<Animator>();
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
    }



    public void PlayAnimation(string animationName)
    {
        if (anim != null)
        {
            anim.Play(animationName);
        }
    }

    public void SetTrigger(string triggerName)
    {
        if (anim != null)
        {
            anim.SetTrigger(triggerName);
        }
    }

    public void SetBool(string boolName, bool state)
    {
        if (anim != null)
        {
            anim.SetBool(boolName, state);
        }
    }

    public void SetFloat(string floatName, float value)
    {
        if (anim != null)
        {
            anim.SetFloat(floatName, value);
        }
    }
}
