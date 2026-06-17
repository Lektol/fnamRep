using UnityEngine.UI;
using UnityEngine;

public class VentDoor: MonoBehaviour
{
    public bool IsOpen = true;
    private Image image;
    private GameObject mainCamera;
    private Energy energy;

    void Start()
    {
        image = GetComponent<Image>();
        mainCamera = GameObject.Find("Main Camera");
        energy = mainCamera.GetComponent<Energy>();
        energy.ONenergyDown += EnergyDown;
    }

    public void EnergyDown()
    {
        if (IsOpen == false)
        {
            UseVentDoor();
        }
    }

    public void OnDestroy()
    {
        energy.ONenergyDown -= EnergyDown;
    }

    public void UseVentDoor()
    {
        if (IsOpen)
        {
            IsOpen = false;
            image.color = new Color(265,0,0);
            energy.using_energy += 0.1f;
            energy.Usage += 1;
            return;
        }
        energy.using_energy -= 0.1f;
        energy.Usage -= 1;
        IsOpen = true;
        image.color = new Color(0,265,0);
    }
}
