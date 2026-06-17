using System.Collections;
using UnityEngine;

public class MenuAnimatronics : MonoBehaviour
{
    [SerializeField] private GameObject[] Animatronics;
    [SerializeField] float min_sec;
    [SerializeField] float max_sec;
    private int index;

    void Start()
    {
        StartCoroutine(Changer(Random.Range(min_sec, max_sec)));
    }

    IEnumerator Changer(float sec)
    {
        yield return new WaitForSeconds(sec);
        Animatronics[index].SetActive(false);
        index = Random.Range(0, Animatronics.Length);
        Animatronics[index].SetActive(true);
        StartCoroutine(Changer(Random.Range(min_sec, max_sec)));
    }
}
