using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoffeePizza : MonoBehaviour
{
    [SerializeField] private GameObject[] Coffee;
    [SerializeField] private GameObject[] Pizza;
    void Start()
    {
        int nightNum = SystemGame.Night;
        for(int i = 0; i != nightNum; i += 1)
        {
            Coffee[i].SetActive(true);
            Pizza[i].SetActive(true);
        }
    }
}
