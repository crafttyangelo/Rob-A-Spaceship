using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    //the Animator on the robber model child
    [SerializeField] private Animator animator;
    //how fast the player must move to count as walking
    [SerializeField] private float moveThreshold = 0.1f;

    private Vector3 lastPosition;
    private float moveSpeed;

    void Start()
    {
        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        Vector3 delta = transform.position - lastPosition;
        delta.y = 0f;
        lastPosition = transform.position;

        moveSpeed = delta.magnitude / Time.fixedDeltaTime;
    }

    void Update()
    {
        //speed 1 plays the clip, speed 0 freezes it on its current frame
        animator.speed = moveSpeed > moveThreshold ? 1f : 0f;
    }
}