using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    private Camera _mainCamera;
    private AudioListener _mainCameraAudio;
    private Energy energy;
    [SerializeField] private GameObject[] Cameras;
    [SerializeField] private Image[] CameraButtonsImages;
    [SerializeField] private GameObject Panel;
    [SerializeField] private GameObject ButtonForArchive;
    [SerializeField] private GameObject PanelSignalError;
    [SerializeField] private GameObject ButtonForCamMan2;
    [SerializeField] private float UsingEnergy = 0.25f;
    public bool tabletIsOpen;
    public bool tabletUseKD = true;
    private int cameraIndex = 0;
    [SerializeField] private Animator _anim;
    private AudioSource _audioSource;
    [SerializeField] AudioClip blipSound;
    private CameraManager2 cameraManager2;

    void Start()
    {
        _mainCamera = GetComponent<Camera>();
        _mainCameraAudio = GetComponent<AudioListener>();
        energy = _mainCamera.GetComponent<Energy>();
        CameraButtonsImages[cameraIndex].color = new Color(0,255,0);
        _audioSource = GetComponent<AudioSource>();
        energy.ONenergyDown += EnergyDown;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Escape) && tabletIsOpen)
        {
            UseTablet();
        }
    }

    public void EnergyDown()
    {
        if (tabletIsOpen)
        {
            tabletUseKD = true;
            UseTablet();
        }
    }

    public void OnDestroy()
    {
        energy.ONenergyDown -= EnergyDown;
    }

    public void UseTablet()
    {
        if (tabletUseKD)
        {
            if (tabletIsOpen)
            {
                StartCoroutine(ClosingTablet());
                tabletIsOpen = !tabletIsOpen;
                StartCoroutine(TabletUseKD());
            }
            else                                    //При открытии сначала идёт войд функция, потом короутина
                                                    //при закрытии наоборот( для анимации планшета и там и там )
            {
                if (SystemGame.IsJumpscare == false && energy.ENERGY >= 1)
                {
                    StartCoroutine(OpeningTablet());
                    tabletIsOpen = !tabletIsOpen;
                    StartCoroutine(TabletUseKD());
                }
            }
        }
    }



    IEnumerator OpeningTablet()
    {
        _anim.SetTrigger("OpenTable");
        ButtonForCamMan2.SetActive(false);
        yield return new WaitForSeconds(0.3f);
        Panel.SetActive(true);
        energy.using_energy += UsingEnergy;
        energy.Usage += 1;
        _mainCamera.enabled = false;
        _mainCameraAudio.enabled = false;
        Cameras[cameraIndex].SetActive(true);
    }
                            


    IEnumerator ClosingTablet()
    {
        Cameras[cameraIndex].SetActive(false);
        Panel.SetActive(false);
        PanelSignalError.SetActive(false);
        energy.using_energy -= UsingEnergy;
        energy.Usage -= 1;
        _mainCamera.enabled = true;
        _mainCameraAudio.enabled = true;
        yield return new WaitForSeconds(0.2f);
        _anim.SetTrigger("CloseTable");
        ButtonForCamMan2.SetActive(true);
    }

    IEnumerator TabletUseKD()
    {
        tabletUseKD = false;
        yield return new WaitForSeconds(0.5f);
        tabletUseKD = true;
    }

    public void ChangeCamera(int index)
    {
        if(index != cameraIndex)
        {
            _audioSource.clip = blipSound;
            _audioSource.Play();
            Cameras[cameraIndex].SetActive(false);
            CameraButtonsImages[cameraIndex].color = new Color(255,255,255);
            cameraIndex = index;
            Cameras[cameraIndex].SetActive(true);
            CameraButtonsImages[cameraIndex].color = new Color(0,255,0);
            if(cameraIndex == 3)
            {
                ButtonForArchive.SetActive(true);
            }
            else
            {
                ButtonForArchive.SetActive(false);
            }
        }
        
    }

    public IEnumerator BreakCamera(int indexCamera)
    {
        if(tabletIsOpen && Cameras[indexCamera].activeSelf)
        {
            PanelSignalError.SetActive(true);
            yield return new WaitForSeconds(1f);
            PanelSignalError.SetActive(false);
        }
    }
}
