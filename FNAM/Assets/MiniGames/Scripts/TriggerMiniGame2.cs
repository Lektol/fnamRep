using UnityEngine.SceneManagement;
using UnityEngine;

public class TriggerMiniGame2 : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene("Night");
    }
}
