using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMusic : MonoBehaviour
{
    [SerializeField] private int minSec;
    [SerializeField] private int maxSec;
    private AudioSource _audioSource;
    [SerializeField] AudioClip[] Musics;
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        StartCoroutine(PlayMusic());
    }

    IEnumerator PlayMusic()
    {
        yield return new WaitForSeconds(Random.Range(minSec, maxSec));
        int numMusic = Random.Range(0, Musics.Length - 1);
        _audioSource.clip = Musics[numMusic];
        _audioSource.Play();
        yield return new WaitForSeconds(Musics[numMusic].length);
        StartCoroutine(PlayMusic());
    }
}
