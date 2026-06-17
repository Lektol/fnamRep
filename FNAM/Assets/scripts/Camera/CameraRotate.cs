using UnityEngine;

public class CameraRotate : MonoBehaviour
{
    [SerializeField] private float minAngle = -30f;
    [SerializeField] private float maxAngle = 30f;
    [SerializeField] private float rotationSpeed = 15f; // Градусов в секунду
    
    private float currentAngle = 0f;
    private float direction = 1f; // 1 для движения вправо, -1 для движения влево

    void Update()
    {
        
        currentAngle += direction * rotationSpeed * Time.deltaTime;
        
      
        if (currentAngle >= maxAngle)
        {
            currentAngle = maxAngle;
            direction = -1f; 
        }
        else if (currentAngle <= minAngle)
        {
            currentAngle = minAngle;
            direction = 1f; 
        }
        
        
        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, currentAngle, transform.eulerAngles.z);
    }
}