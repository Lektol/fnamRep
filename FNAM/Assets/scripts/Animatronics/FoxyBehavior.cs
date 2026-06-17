using System.Collections;
using UnityEngine;

public class FoxyBehavior : Animatronics1Behavior
{
    [Range(0f,1f)] [SerializeField] private float chanceToSound;
    [SerializeField] protected AudioClip songSound;
    protected override void Start()
    {
        switch (SystemGame.Night)
        {
            case 2:
                min_sec -= 50;
                max_sec -= 40;
                GoAwayScaleOfAggression -= 5;
                break;
            case 3:
                min_sec -= 60;
                max_sec -= 50;
                GoAwayScaleOfAggression -= 5;
                break;
            case 4:
                min_sec -= 70;
                max_sec -= 70;
                GoAwayScaleOfAggression -= 10;
                break;
            case 5:
                min_sec -= 75;
                max_sec -= 75;
                GoAwayScaleOfAggression -= 20;
                scaleOfAggression -= 10;
                break;
        }
        base.Start();
    }

    protected override IEnumerator ChangePos()
    {
        PlaySimpleSound();
        yield return StartCoroutine(base.ChangePos());
    }


    protected override int IndexForBreakingCamera()
    {
        switch (currentPoint)
        {
            case 0:
                return 5;
            case 1:
                return 5;
            case 2:
                return 3;
            case 3:
                return 1;
            case 4:
                return 1;
        }
        return 1;
    }

    protected override IEnumerator Jumpscare()
    {
        _audioSource.volume = 1f;
        yield return base.Jumpscare();
    }

    void PlaySimpleSound()
    {
        float currentChance = Random.Range(0f, 1f);
        if(currentChance <= chanceToSound)
        {
            _audioSource.volume = 0.05f;
            _audioSource.clip = songSound;
            _audioSource.Play();
        }
    }
}
