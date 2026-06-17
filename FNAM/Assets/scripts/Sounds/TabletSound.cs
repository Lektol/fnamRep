using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TabletSound : MonoBehaviour
{
    private AudioSource _audioSource;
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void Sound()
    {
        _audioSource.pitch = Random.Range(0.8f, 1f);
        _audioSource.Play();
    }

}
