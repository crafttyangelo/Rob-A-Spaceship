using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EnemyVision : MonoBehaviour
{
    [Header("Vision Cone")]
    public Transform player;                 //drag the player capsule here
    public float viewDistance = 8f;          //how far the enemy can see
    [Range(1f, 180f)]
    public float viewAngle = 60f;            //total cone angle in degrees
    public float eyeHeight = 1f;             //raycast origin height above the enemy's pivot
    public LayerMask obstacleMask;           //walls/objects that block vision (NOT the player or enemy)

    [Header("Detection")]
    public float timeToLose = 2f;            //seconds in view before losing
    public float cooldownSpeed = 1f;         //how fast the timer drains when out of sight

    private float detectionTimer = 0f;

    public Animator transition;
    private bool isLosing = false;

    void Update()
    {
        if (player == null) return;

        if (CanSeePlayer())
        {
            detectionTimer += Time.deltaTime;

            if (detectionTimer >= timeToLose)
            {
                isLosing = true;
                StartCoroutine(LoadLossScreen());
            }
        }
        else
        {
            //slowly forgets the player if they escape
            detectionTimer = Mathf.Max(0f, detectionTimer - cooldownSpeed * Time.deltaTime);
        }
    }
    //Gives transition for changing scenes when caught.
    IEnumerator LoadLossScreen()
    {
        if (transition != null)
        {
            transition.SetTrigger("Start");
            yield return new WaitForSeconds(1);
        }

        SceneManager.LoadScene("Loss Screen");
    }

    bool CanSeePlayer()
    {
        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f; // flatten so height differences don't affect the angle

        // 1. Distance check
        if (toPlayer.magnitude > viewDistance) return false;

        // 2. Angle check (is the player inside the cone?)
        float angle = Vector3.Angle(transform.forward, toPlayer);
        if (angle > viewAngle * 0.5f) return false;

        // 3. Line of sight check (is a wall in the way?)
        Vector3 targetPos = player.position + Vector3.up * eyeHeight;
        Vector3 dir = targetPos - eyePos;
        if (Physics.Raycast(eyePos, dir.normalized, out RaycastHit hit, viewDistance, obstacleMask))
        {
            // something blocking was hit before reaching the player
            return false;
        }

        return true;
    }

    // Draws the cone in the Scene view so you can tune it
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;
        Gizmos.DrawRay(transform.position, left * viewDistance);
        Gizmos.DrawRay(transform.position, right * viewDistance);
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}