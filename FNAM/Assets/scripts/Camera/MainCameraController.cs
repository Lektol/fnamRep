using UnityEngine;

public class MainCameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private float sensitivity = 150f;
    [SerializeField] private float maxAngle = 15f;
    [SerializeField] [Range(0f, 0.5f)] private float edgeZonePercent = 0.33f; // 33% с каждой стороны
    
    private float currentRotation = 0f;
    
    void Update()
    {
        if (SystemGame.IsJumpscare) return;
        
        HandleCameraRotation();
    }
    
    void HandleCameraRotation()
    {
        // Нормализуем позицию мыши от 0 до 1
        float normalizedMouseX = Input.mousePosition.x / Screen.width;
        
        float leftEdge = edgeZonePercent;
        float rightEdge = 1f - edgeZonePercent;
        
        // Левая зона (0% - 33%)
        if (normalizedMouseX < leftEdge)
        {
            // Плавное изменение скорости: 1 на краю, 0 у границы зоны
            float intensity = 1f - (normalizedMouseX / leftEdge);
            currentRotation -= sensitivity * Time.deltaTime * intensity;
        }
        // Правая зона (67% - 100%)
        else if (normalizedMouseX > rightEdge)
        {
            float intensity = (normalizedMouseX - rightEdge) / edgeZonePercent;
            currentRotation += sensitivity * Time.deltaTime * intensity;
        }
        // Центральная зона (33% - 67%) - опциональное возвращение к центру
        else
        {
            // Раскомментировать для плавного возврата в центр:
            // currentRotation = Mathf.Lerp(currentRotation, 0f, Time.deltaTime * 5f);
        }
        
        // Ограничиваем вращение
        currentRotation = Mathf.Clamp(currentRotation, -maxAngle, maxAngle);
        
        // Используем локальное вращение
        transform.localRotation = Quaternion.Euler(0f, currentRotation, 0f);
    }
}