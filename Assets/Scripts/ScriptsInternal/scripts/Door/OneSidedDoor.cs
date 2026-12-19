using System;
using UnityEngine;

public class OneSidedDoor : MonoBehaviour
{

    private Animator animator;
    [SerializeField]
    private bool unlocksBackward;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void UnlockDoor()
    {
        if (unlocksBackward)
        {
            animator.Play(AnimationNames.DOOR_OPEN_BACKWARD_ANIMATION);
        }
        else
        {
            animator.Play(AnimationNames.DOOR_OPEN_DEFAULT_ANIMATION);
        }
        
    }

}
