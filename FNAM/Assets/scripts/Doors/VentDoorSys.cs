using UnityEngine;

public class VentDoorSys : MonoBehaviour
{
    [SerializeField] private VentDoor[] doors;
    public void UseDoor(int index)
    {
        if(doors[index].IsOpen == false)
        {
            doors[index].UseVentDoor();
        }
        else
        {
            foreach(VentDoor door in doors)
            {
                if(door.IsOpen == false)
                {
                    door.UseVentDoor();
                }
            }
            doors[index].UseVentDoor();
        }
        
    }

    public bool IsDoorOpened(int index)
    {
        return doors[index].IsOpen;
    }
}
