using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class Animatronics1Behavior : MonoBehaviour
{
    [SerializeField] protected Transform[] points;
    protected int currentPoint;
    [SerializeField] protected int scaleOfAggression;
    [SerializeField] protected int JumpscareScaleOfAggression;
    [SerializeField] protected int GoAwayScaleOfAggression;
    [SerializeField] protected float min_sec;
    [SerializeField] protected float max_sec;
    [SerializeField] protected float secBeforeVideo;
    [SerializeField] protected Door door;
    [SerializeField] protected GameObject mainCamera;
    protected GameObject Canvas;
    protected CameraManager cameraManager;
    protected CameraManager2 cameraManager2;
    protected Transform mainCameraTransform;
    protected Video mainCameraVideo;
    protected AudioSource _audioSource;
    [SerializeField] protected AudioClip ScreamerSound;
    [SerializeField] protected int eulerJumpscare;
    protected Animator _anim;

    protected virtual void Start()
    {
        cameraManager = mainCamera.GetComponent<CameraManager>();
        cameraManager2 = mainCamera.GetComponent<CameraManager2>();
        mainCameraTransform = mainCamera.GetComponent<Transform>();
        mainCameraVideo = mainCamera.GetComponent<Video>();
        _anim = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        NextMove();
        Canvas = GameObject.Find("Canvas");
    }

    protected virtual void NextMove()
    {
        if(currentPoint != points.Length - 2)
        {
            StartCoroutine(ChangePos());
        }
        else
        {
            StartCoroutine(WaitingDoor());
        }
    }
    protected virtual IEnumerator ChangePos()
    {
        yield return new WaitForSeconds(Random.Range(min_sec, max_sec));

        cameraManager.StartCoroutine(cameraManager.BreakCamera(IndexForBreakingCamera()));
        currentPoint += 1;
        cameraManager.StartCoroutine(cameraManager.BreakCamera(IndexForBreakingCamera()));
        NewPos();
        _anim.SetTrigger("" + currentPoint);
        NextMove();
    }

    protected abstract int IndexForBreakingCamera();

    protected void NewPos()
    {
        transform.position = points[currentPoint].position;
        transform.localScale = points[currentPoint].localScale;
        transform.rotation = points[currentPoint].rotation;
    }

    protected virtual IEnumerator WaitingDoor()
    {
        yield return new WaitForSeconds(0.5f);
        if (door.IsOpen)
        {
            scaleOfAggression += 1;
        }
        else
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

    protected virtual IEnumerator Jumpscare()
    {
        if (SystemGame.IsJumpscare == false)
        {
            int jumpscareIndex = points.Length - 1;
            SystemGame.IsJumpscare = true;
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

    void OffSound()
    {
        _audioSource.volume = 0f;
    }

    void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
