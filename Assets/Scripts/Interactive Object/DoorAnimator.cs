using UnityEngine;

public class DoorAnimator : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void OpenDoor()
    {
        if (animator != null)
            animator.SetTrigger("Open");
    }
}
