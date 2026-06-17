using UnityEngine;

public class LightButtonDoor : MonoBehaviour
{
    [SerializeField] private GameObject PointLight;
    [SerializeField] private float UsingEnergy = 0.125f;
    private GameObject mainCamera;
    private Energy energy;

    void Start()
    {
        mainCamera = GameObject.Find("Main Camera");
        energy = mainCamera.GetComponent<Energy>();
        energy.ONenergyDown += EnergyDown;
    }

    public void EnergyDown()
    {
        if (PointLight.activeSelf)
        {
            PointLight.SetActive(false);
            energy.using_energy -= UsingEnergy;
            energy.Usage -= 1;
        }
    }

    public void OnDestroy()
    {
        energy.ONenergyDown -= EnergyDown;
    }

    void OnMouseDown()
    {
        if(SystemGame.IsJumpscare == false && energy.ENERGY >= 1)
        {
            PointLight.SetActive(true);
            energy.using_energy += UsingEnergy;
            energy.Usage += 1;
        }
        
    }
    void OnMouseUp()
    {
        if(energy.ENERGY >= 1)
        {
            PointLight.SetActive(false);
            energy.using_energy -= UsingEnergy;
            energy.Usage -= 1; 
        }
        
    }
}
