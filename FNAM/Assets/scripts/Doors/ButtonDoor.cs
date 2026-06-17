using UnityEngine;

public class ButtonDoor : MonoBehaviour
{
    [SerializeField] private Door door;


    // Update is called once per frame
    void OnMouseDown()
    {
        if(SystemGame.IsJumpscare == false)
        {
            door.UseDoor();
        }
        
    }
}
