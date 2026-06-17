using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndoBehavior : Animatronics1Behavior
{
    [Range(0f,1f)] public float ChanceToRight;
    [Range(0f,1f)] public float ChanceToBreakSystem;
    [SerializeField] private Door door2;

    protected override void Start()
    {
        switch (SystemGame.Night)
        {
            case 1:
                return;
            case 2:
                min_sec -= 10;
                max_sec -= 20;
                GoAwayScaleOfAggression -= 5;
                break;
            case 3:
                min_sec -= 15;
                max_sec -= 25;
                GoAwayScaleOfAggression -= 5;
                break;
            case 4:
                min_sec -= 20;
                max_sec -= 30;
                GoAwayScaleOfAggression -= 15;
                break;
            case 5:
                min_sec -= 25;
                max_sec -= 35;
                GoAwayScaleOfAggression -= 20;
                scaleOfAggression -= 5;
                break;
        }
        // if(SystemGame.Night == 1)
        // {
        //     return;
        // }
        base.Start();
    }
    protected override void NextMove()
    {   
        if(currentPoint != 2 && currentPoint != 3)
        {
            StartCoroutine(ChangePos());
        }
        else
        {
            StartCoroutine(WaitingDoor());
        }
    }

    protected override IEnumerator ChangePos()
    {
        yield return new WaitForSeconds(Random.Range(min_sec, max_sec));
        cameraManager.StartCoroutine(cameraManager.BreakCamera(IndexForBreakingCamera()));
        if(currentPoint == 1)
        {
            float chance = Random.Range(0f,1f);
            if(chance <= ChanceToRight)
            {
                currentPoint = 3;
            }
            else
            {
                currentPoint = 2;
            }
        }
        else
        {
            currentPoint += 1;
        }
        cameraManager.StartCoroutine(cameraManager.BreakCamera(IndexForBreakingCamera()));
        NewPos();
        _anim.SetTrigger("" + currentPoint);
        NextMove();
    }

    protected override IEnumerator WaitingDoor(){

        yield return new WaitForSeconds(0.5f);
        if (door.IsOpen && currentPoint == 2)
        {
            scaleOfAggression += 1;
        }
        else if(door.IsOpen == false && currentPoint == 2)
        {
            scaleOfAggression -= 1;
        }
        else if(door2.IsOpen && currentPoint == 3)
        {
            scaleOfAggression += 1;
        }
        else if(door2.IsOpen == false && currentPoint == 3)
        {
            scaleOfAggression -= 1;
        }

        if(scaleOfAggression == JumpscareScaleOfAggression)
        {
            StartCoroutine(Jumpscare());
        }
        else if(scaleOfAggression == GoAwayScaleOfAggression)
        {
            scaleOfAggression = 0;
            
            cameraManager.StartCoroutine(cameraManager.BreakCamera(IndexForBreakingCamera()));
            currentPoint = 0;
            cameraManager.StartCoroutine(cameraManager.BreakCamera(IndexForBreakingCamera()));

            NewPos();
            _anim.SetTrigger("" + currentPoint);
            StartCoroutine(ChangePos());
        }
        else
        {
            StartCoroutine(WaitingDoor());
        }
    }

    protected override IEnumerator Jumpscare(){
        if (SystemGame.IsJumpscare == false)
        {
            SystemGame.IsJumpscare = true;
            int jumpscareIndex;
            if(currentPoint == 2)
            {
                jumpscareIndex = 4;
                eulerJumpscare = -20;
            }
            else
            {
                jumpscareIndex = 5;
                eulerJumpscare = 10;
            }
            if (cameraManager.tabletIsOpen)
            {
                cameraManager.UseTablet();
                yield return new WaitForSeconds(0.25f);
            }
            else if (cameraManager2.tabletIsOpen)
            {
                cameraManager2.UseTablet();
                yield return new WaitForSeconds(0.25f);
            }
            Canvas.SetActive(false);
            currentPoint = jumpscareIndex;
            mainCameraTransform.rotation = Quaternion.Euler(0,eulerJumpscare,0);
            NewPos();
            _audioSource.clip = ScreamerSound;
            _audioSource.Play();
            _anim.SetTrigger("Jumpscare");
            StartCoroutine(mainCameraVideo.playVideo(secBeforeVideo));
            Invoke("OffSound",secBeforeVideo);
            Invoke("MainMenu",4f);
        }
    }

    protected override int IndexForBreakingCamera()
    {
        switch (currentPoint)
        {
            case 0:
                return 4;
            case 1:
                return 4;
            case 2:
                return 0;
            case 3:
                return 1;
        }
        return 1;
    }
}
