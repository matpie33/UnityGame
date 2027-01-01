using System;
using UnityEngine;

public class DoorUnlockTrigger : MonoBehaviour
{

    [SerializeField]
    private GameObject doorToUnlock;
    public bool isPlayerInside { get; private set; } = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Tags.PLAYER))
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Tags.PLAYER))
        {
            isPlayerInside = false;
        }
    }


}
