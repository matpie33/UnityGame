using System;
using UnityEngine;

public class DoorUnlockTrigger : MonoBehaviour
{

    [SerializeField]
    private GameObject doorToUnlock;
    private EventQueue eventQueue;
    private bool isPlayerInside;

    private void Start()
    {
        eventQueue = FindAnyObjectByType<EventQueue>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Tags.PLAYER))
        {
            eventQueue.SubmitEvent(new EventDTO(EventType.DOOR_UNLOCK_TRIGGER_ENTERED, gameObject));
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Tags.PLAYER))
        {
            eventQueue.SubmitEvent(new EventDTO(EventType.DOOR_UNLOCK_TRIGGER_EXITED, gameObject));
            isPlayerInside = false;
        }
    }

    private void Update()
    {
        if (ActionKeys.IsKeyPressed(ActionKeys.INTERACT) && isPlayerInside)
        {
            doorToUnlock.GetComponent<OneSidedDoor>().UnlockDoor();
            eventQueue.SubmitEvent(new EventDTO(EventType.DOOR_UNLOCK_TRIGGER_EXITED, gameObject));
            Destroy(gameObject);
        }
    }

}
