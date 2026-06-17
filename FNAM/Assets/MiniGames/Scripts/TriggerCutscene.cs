using UnityEngine;
using UnityEngine.Playables;

public class TriggerCutscene : MonoBehaviour
{
    private PlayableDirector playableDirector; 
    private bool alreadyTriggered = false;
    void Start()
    {
        playableDirector = GetComponent<PlayableDirector>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !alreadyTriggered)
        {
            other.GetComponent<movePlayer>().canMove = false;
            alreadyTriggered = true;
            playableDirector.Play();
        }
    }
}
