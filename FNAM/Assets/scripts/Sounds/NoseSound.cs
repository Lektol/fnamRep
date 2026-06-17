using UnityEngine;

public class NoseSound : MonoBehaviour
{
    private AudioSource _audioSource;
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        if(SystemGame.IsJumpscare == false)
        {
            _audioSource.Play();
        }
    }
}
