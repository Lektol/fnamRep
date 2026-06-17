using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class SystemGame : MonoBehaviour
{
    public static bool IsJumpscare;
    public static bool IsWin;
    public static int Night = 1;

    void Start()
    {
        IsJumpscare = false;
        EventManager.ONwin += Win;
    }

    void Win()
    {
        IsJumpscare = true;
        if(Night == 5)          
        {
            IsWin = true;
            Invoke("MiniGame3", 13);
        }
        else
        {
            Night += 1;
            IsWin = true;
            Invoke("MainMenu", 13);
        }
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void MiniGame3()
    {
        SceneManager.LoadScene("MiniGame3");
    }

    void OnDisable()
    {
        EventManager.ONwin -= Win;
    }
}
