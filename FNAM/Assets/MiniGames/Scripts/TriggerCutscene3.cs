using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TriggerCutscene3 : MonoBehaviour
{
    [SerializeField] PlayableDirector _playableDirector;
    [SerializeField] float sec;
    void Start()
    {
        Invoke("PlayCutscene", sec);
    }

    void PlayCutscene()
    {
        _playableDirector.Play();
    }

    
}
