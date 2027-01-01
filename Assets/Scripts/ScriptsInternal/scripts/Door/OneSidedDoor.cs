using System;
using UnityEngine;

public class OneSidedDoor : Interactable
{

    private Animator animator;
    [SerializeField]
    private bool unlocksBackward;
    private DoorUnlockTrigger doorUnlockTrigger;

    private void Start()
    {
        animator = GetComponent<Animator>();
        doorUnlockTrigger = GetComponentInChildren<DoorUnlockTrigger>();
    }

    public bool CanUnlockDoor()
    {
        return doorUnlockTrigger.isPlayerInside;
    }

    public override void Interact(UnityEngine.Object data)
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
