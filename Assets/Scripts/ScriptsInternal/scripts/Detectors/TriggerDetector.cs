using UnityEngine;

public class TriggerDetector : MonoBehaviour
{
    public bool isColliding { get; private set; }
    private int collisionCount = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger)
        {
            isColliding = true;
            collisionCount++;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.isTrigger)
        {
            collisionCount--;
            if (collisionCount == 0)
            {
                isColliding= false;
            }
        }
    }
}
