using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    //positions the enemy will walk back a forth between
    public Transform[] positions;
    //speed of enemy
    public float speed = 3f;
    //speed of rotation when turning
    public float rotationspeed;
    //sets current position
    private int currentPosition = 0;
    

    void Update()
    {
        if (positions.Length == 0 ) return;

        Transform target = positions[currentPosition];

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        #region FaceTheDirection
    
        //gets the direction of the targeted position
        Vector3 movementDirection = target.position - transform.position;
        movementDirection.y = 0f;
        movementDirection.Normalize();

        //face the direction that you are moving
        if (movementDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(movementDirection, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationspeed * Time.deltaTime);
        }
        #endregion

        //makes the enemy switch positions once they reach the next one
        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            currentPosition = (currentPosition + 1) % positions.Length;
        }
    }
}
