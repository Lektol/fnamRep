using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static event Action ONstartGame;
    public static event Action ONwin;
    public static void StartGameEvent()
    {
        ONstartGame?.Invoke();
    }

    public static void WinEvent()
    {
        ONwin?.Invoke();
    }
}
