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
        if (Input.GetKey(KeyCode.W))
        {
            animator.SetBool("isWalking", true);
        }

        if(!Input.GetKey(KeyCode.W))
        {
            animator.SetBool("isWalking", false);
        }

    }
}
