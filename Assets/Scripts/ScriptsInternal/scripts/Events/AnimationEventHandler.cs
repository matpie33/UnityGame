using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Serialization;

public class AnimationEventHandler : Observer
{
    private CharacterController characterController;
    private GameObject key;

    [SerializeField]
    private Transform keyTargetPosition;

    [SerializeField]
    private GameObject rightHandObject;

    [SerializeField]
    [FormerlySerializedAs("rigTarget")]
    private GameObject leftHandTarget;

    [SerializeField]
    private GameObject rightHandTarget;

    private GameObject rightHandTargetObject;

    [SerializeField]
    private TwoBoneIKConstraint rightHandRig;

    [SerializeField]
    private float properStepHeight;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (rightHandTargetObject != null)
        {
            rightHandTarget.transform.position = rightHandTargetObject.transform.position;
        }
    }

    public void AdjustHeight()
    {
        transform.Translate(
            transform.up * (characterController.currentWallHeight - properStepHeight)
        );
    }

    public void PushTheButton()
    {
        characterController.playerState.objectToInteractWith.Interact(gameObject);
    }

    public void ClearRightHandRigWeight()
    {
        rightHandRig.weight = 0;
    }

    public void SetRightHandTargetPosition(Lever lever)
    {
        rightHandTargetObject = lever.transform.Find("HandTarget").gameObject;
    }

    public void JumpStart()
    {
        Invoke(nameof(Jump), 0.2f);
        
    }
    private void Jump ()
    {
        characterController.stateMachine.ChangeState(characterController.stateMachine.jumpState);
        characterController.rigidbody.isKinematic = false;
    }

    public void DoorOpeningSpawnKey()
    {
        LockedDoor door = (LockedDoor)characterController.playerState.objectToInteractWith;
        characterController.playerBackpack.RemoveObject(
            door.requiredKey.GetComponent<Pickable>().definition
        );
        key = Instantiate(door.requiredKey);
        key.transform.parent = keyTargetPosition.transform;
        key.transform.localPosition = Vector3.zero;
        key.transform.localRotation = Quaternion.Euler(9, -52, -81);
    }

    public void DoorOpeningDestroyKey()
    {
        Destroy(key);
        key = null;
    }

    public void DoorOpeningAnimationFinished()
    {
        characterController.playerState.objectToInteractWith.Interact(this);
    }

    public void PickinObjectsAttachToHand()
    {
        Pickable pickableObject = (Pickable)characterController.playerState.objectToInteractWith;

        pickableObject.GetComponent<Collider>().enabled = false;
        pickableObject.transform.SetParent(rightHandObject.transform);
        pickableObject.transform.localPosition = new Vector3(0, 0, 0);
    }

    public void PickingObjectsSetRigTarget()
    {
        Pickable pickableObject = (Pickable)characterController.playerState.objectToInteractWith;
        characterController.playerBackpack.addObject(pickableObject);

        leftHandTarget.transform.position = pickableObject.gameObject.transform.position;
    }

    public void PickingObjectsDestroyObject()
    {
        PlayerState playerState = characterController.playerState;
        playerState.objectToInteractWith.gameObject.SetActive(false);
        playerState.objectToInteractWith = null;
        playerState.isPickingObject = false;
    }

    public void PullLeverStarts()
    {
        Lever lever = (Lever)characterController.playerState.objectToInteractWith;
        lever.Interact(gameObject);
    }

    public override void OnEvent(EventDTO eventDTO)
    {
        if (eventDTO.eventType.Equals(EventType.GATE_OPENED))
        {
            ClearRightHandRigWeight();
        }
    }
}
