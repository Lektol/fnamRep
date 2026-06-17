using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;

public class EnnardBehavior : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private int currentPoint;
    [SerializeField] private int scaleOfAggression;
    [SerializeField] private int JumpscareScaleOfAggression;
    [SerializeField] private int GoAwayScaleOfAggression;
    [SerializeField] private float min_sec;
    [SerializeField] private float max_sec;
    [SerializeField] private float secondsBeforeDead;
    [SerializeField] private float secBeforeVideo;
    [SerializeField] private GameObject mainCamera;
    private VentDoorSys _ventDoorSys;
    private GameObject Canvas;
    private CameraManager cameraManager;
    private CameraManager2 cameraManager2;
    private Transform mainCameraTransform;
    private Video mainCameraVideo;
    private AudioSource _audioSource;
    [SerializeField] private AudioClip ScreamerSound;
    [SerializeField] private AudioClip StepsSound;
    [SerializeField] private int eulerJumpscare;
    private Animator _anim;

    void Start()
    {
        switch (SystemGame.Night)
        {
            case 1:
                return;
            case 2:
                return;
            case 3:
                min_sec -= 10;
                max_sec -= 10;
                GoAwayScaleOfAggression -= 5;
                break;
            case 4:
                min_sec -= 20;
                max_sec -= 30;
                GoAwayScaleOfAggression -= 10;
                scaleOfAggression -= 5;
                break;
            case 5:
                min_sec -= 25;
                max_sec -= 35;
                GoAwayScaleOfAggression -= 20;
                scaleOfAggression -= 10;
                break;
        }
        cameraManager = mainCamera.GetComponent<CameraManager>();
        cameraManager2 = mainCamera.GetComponent<CameraManager2>();
        mainCameraTransform = mainCamera.GetComponent<Transform>();
        mainCameraVideo = mainCamera.GetComponent<Video>();
        _ventDoorSys = mainCamera.GetComponent<VentDoorSys>();
        _anim = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        StartCoroutine(NextMove());
        Canvas = GameObject.Find("Canvas");
    }

    IEnumerator NextMove()
    {
        if(currentPoint == 0)
        {
            yield return new WaitForSeconds(Random.Range(min_sec, max_sec));
            int steps = Random.Range(1,4);
            ChangePos(steps);
            Debug.Log("Пошёл на " + steps);
        }
        else if (currentPoint == 4)
        {
            yield return new WaitForSeconds(Random.Range(min_sec, max_sec));
            ChangePos(1); 
            Debug.Log("Пошёл на 1");
        }
        else if(currentPoint == 5)
        {
            StartCoroutine(WaitToKill());
        }
        else
        {
            StartCoroutine(WaitingDoor());
        }
    }
    void ChangePos(int steps)
    {
        cameraManager2.StartCoroutine(cameraManager2.BreakCamera(IndexForBreakingCamera()));
        currentPoint += steps;

        _audioSource.pitch = Random.Range(0.8f, 1f);
        _audioSource.clip = StepsSound;
        _audioSource.Play();

        cameraManager2.StartCoroutine(cameraManager2.BreakCamera(IndexForBreakingCamera()));
        NewPos();
        StartCoroutine(NextMove());
    }

    int IndexForBreakingCamera()
    {
        switch (currentPoint)
        {
            case 0:
                return 0;
            case 1:
                return 3;
            case 2:
                return 2;
            case 3:
                return 1;
            case 4:
                return 0;
        }
        return 1;
    }

    void NewPos()
    {
        transform.position = points[currentPoint].position;
        transform.localScale = points[currentPoint].localScale;
        transform.rotation = points[currentPoint].rotation;
    }

    IEnumerator WaitingDoor()
    {
        yield return new WaitForSeconds(0.5f);
        if (_ventDoorSys.IsDoorOpened(currentPoint - 1))
        {
            scaleOfAggression += 1;
        }
        else
        {
            scaleOfAggression -= 1;
        }

        if(scaleOfAggression == JumpscareScaleOfAggression)
        {
            Debug.Log("Пошёл на 4");
            switch (currentPoint)
            {
                case 1:
                    ChangePos(3);
                    break;
                case 2:
                    ChangePos(2);
                    break;
                case 3:
                    ChangePos(1);
                    break;
            }
            
        }
        else if(scaleOfAggression == GoAwayScaleOfAggression)
        {
            scaleOfAggression = 0;
            ChangePos(-currentPoint);
        }
        else
        {
            StartCoroutine(WaitingDoor());
        }
    }

    IEnumerator WaitToKill()
    {
        yield return new WaitForSeconds(secondsBeforeDead);
        StartCoroutine(Jumpscare());
    }

    IEnumerator Jumpscare()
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

