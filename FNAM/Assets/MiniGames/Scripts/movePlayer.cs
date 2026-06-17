using UnityEngine;
using UnityEngine.SceneManagement;

public class movePlayer : MonoBehaviour
{
    public float speed = 0.5f;
    private Vector2 moveVector;
    private int x;
    private Animator animator;
    public bool canMove = true;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (canMove)
        {
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                {
                    x = -1;
                }
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                {
                    x = 1;
                }
            else
                {
                    x = 0;
                }
        }
        else
        {
            x = 0;
        }

        if (Input.GetKey(KeyCode.Escape))
        {
            SceneManager.LoadScene("Night");
        }
        moveVector.x = x;
        animator.SetInteger("X", x);
    }
    void FixedUpdate()
    {
        transform.Translate(moveVector * speed * Time.fixedDeltaTime);
    }
}