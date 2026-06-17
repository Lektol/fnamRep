using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    public bool IsOpen = true;
    [SerializeField] private float UsingEnergy = 0.25f;
    public bool doorUseKD = true;
    private Animator _anim;
    private GameObject mainCamera;
    private Energy energy;
    void Start()
    {
        mainCamera = GameObject.Find("Main Camera");
        energy = mainCamera.GetComponent<Energy>();
        _anim = GetComponent<Animator>();
        energy.ONenergyDown += EnergyDown;
    }

    public void EnergyDown()
    {
        if (IsOpen == false)
        {
            doorUseKD = true;
            UseDoor();
        }
    }

    public void OnDestroy()
    {
        energy.ONenergyDown -= EnergyDown;
    }

    public void UseDoor()
    {
        if (doorUseKD)
        {
            if(IsOpen && energy.ENERGY >= 1)
            {
              _anim.SetTrigger("GoDown");
              IsOpen = !IsOpen;
              energy.using_energy += UsingEnergy;
              energy.Usage += 1;
              StartCoroutine(DoorUseKD());
            }
            else if(IsOpen == false)
            {
            _anim.SetTrigger("GoUp");
            IsOpen = !IsOpen;
            energy.using_energy -= UsingEnergy;
            energy.Usage -= 1;
            StartCoroutine(DoorUseKD());
            }
        }
    }

    IEnumerator DoorUseKD()
    {
        doorUseKD = false;
        yield return new WaitForSeconds(0.35f);
        doorUseKD = true;
    }
}
