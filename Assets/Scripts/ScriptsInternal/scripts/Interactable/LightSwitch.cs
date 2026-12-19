using UnityEngine;

public class LightSwitch : Interactable, Restorable
{
    [SerializeField]
    private GameObject[] lightsToSwitch;


    public override void Interact(Object data)
    {
        SwitchLights();
    }

    private void SwitchLights()
    {
        foreach (var light in lightsToSwitch)
        {
            light.GetComponent<Light>().enabled = !light.GetComponent<Light>().enabled;
        }
    }

    public void RestoreState()
    {
        SwitchLights();
    }

}
