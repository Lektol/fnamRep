using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Video : MonoBehaviour
{
    [SerializeField] private GameObject VideoPlayer;

    public IEnumerator playVideo(float sec)
    {
        yield return new WaitForSeconds(sec);
        VideoPlayer.SetActive(true);
    }
}
