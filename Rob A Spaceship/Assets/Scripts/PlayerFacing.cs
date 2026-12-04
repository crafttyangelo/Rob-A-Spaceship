using UnityEngine;

public class PlayerFacing : MonoBehaviour
{
    //the object to rotate (the robber model, or its Visual parent)
    [SerializeField] private Transform model;
    //how fast the model turns
    [SerializeField] private float turnSpeed = 540f;

    private Vector3 lastPosition;
    private Vector3 moveVelocity;

    void Start()
    {
        lastPosition = transform.position;
    }

    void FixedUpdate()
    {
        Vector3 delta = transform.position - lastPosition;
        delta.y = 0f;
        lastPosition = transform.position;

        moveVelocity = delta / Time.fixedDeltaTime;
    }

    void Update()
    {
        //only turn while actually moving
        if (moveVelocity.sqrMagnitude < 0.01f) return;

        Quaternion target = Quaternion.LookRotation(moveVelocity.normalized, Vector3.up);
        model.rotation = Quaternion.RotateTowards(model.rotation, target, turnSpeed * Time.deltaTime);
    }
}