using UnityEngine.SceneManagement;
using UnityEngine;

public class FinalTrigger : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    void Start()
    {
        audioSource.Stop();
        Invoke("PlayGame", 2);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Night");
    }
}
