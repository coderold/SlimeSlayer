using UnityEngine;

public class AnimationStateControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        bool isWalking = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);
        bool runPressed = Input.GetKey(KeyCode.LeftShift);

        if (isWalking && !runPressed)
        {
            animator.SetBool("isWalking", true);
            animator.speed = 1;
            
        }

        if(!isWalking)
        {
            animator.SetBool("isWalking", false);
        }

        if(isWalking && runPressed)
        {
            animator.speed = 2;
        }

    }
}
