using UnityEngine;
using UnityEngine.Video;

public class InstantVideoOnAwake : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    
    void Awake()  // Awake выполняется ДО Start
    {
        videoPlayer = GetComponent<VideoPlayer>();
        
        // Сохраняем настройку playOnAwake
        bool shouldPlayOnAwake = videoPlayer.playOnAwake;
        
        // Временно отключаем автостарт
        videoPlayer.playOnAwake = false;
        
        // Подготавливаем видео немедленно
        videoPlayer.Prepare();
        
        // Восстанавливаем настройку
        videoPlayer.playOnAwake = shouldPlayOnAwake;
    }
    
    void Start()
    {
        // К этому моменту видео уже подготовлено
        if (videoPlayer.playOnAwake && !videoPlayer.isPlaying)
        {
            videoPlayer.Play();
        }
    }
}