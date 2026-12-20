using UnityEngine;

public class LightOffAtStart : MonoBehaviour
{

    void Start()
    {
        GetComponent<Light>().enabled = false;
    }

}