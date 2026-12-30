using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationE : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayStart()
    {
        if (animator == null) animator = GetComponent<Animator>();
        animator.Play("Start", 0, 0f);
    }

    public IEnumerator PlayEndAndWait(float seconds)
    {
        if (animator == null) animator = GetComponent<Animator>();
        animator.Play("End", 0, 0f);
        yield return new WaitForSeconds(seconds);
    }
}
