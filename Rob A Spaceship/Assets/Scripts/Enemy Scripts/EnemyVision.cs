using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class EnemyVision : MonoBehaviour
{
    [Header("Vision Cone")]
    public Transform player;
    public float viewDistance = 8f;
    [Range(1f, 180f)]
    public float viewAngle = 60f;
    public float eyeHeight = 1f;
    public LayerMask obstacleMask;

    [Header("Detection")]
    public float timeToLose = 2f;
    public float cooldownSpeed = 1f;
    private float detectionTimer = 0f;
    public Animator transition;
    private bool isLosing = false;

    [Header("Popup")]
    [SerializeField] private GameObject popup;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private Vector3 popupOffset = new Vector3(0f, 1f, 1f);

    [Header("Close Range")]
    public float closeRange = 2f;
    private float distanceToPlayer;

    //hides dection popup at the start
    void Start()
    {
        if (popup != null) popup.SetActive(false);
    }

    void Update()
    {
        if (player == null || isLosing) return;

        if (CanSeePlayer())
        {
            if (distanceToPlayer <= closeRange)
        {
            detectionTimer = timeToLose;   //instantly caught
        }
        else
        {
            detectionTimer += Time.deltaTime;
        }

            if (detectionTimer >= timeToLose)
            {
                isLosing = true;
                ShowCaught();
                StartCoroutine(LoadLossScreen());
                return;
            }
        }
        else
        {
            //slowly forgets the player if they escape
            detectionTimer = Mathf.Max(0f, detectionTimer - cooldownSpeed * Time.deltaTime);
        }

        UpdatePopup();
    }

    void UpdatePopup()
    {
        if (popup == null) return;

        bool show = detectionTimer > 0f;
        popup.SetActive(show);
        if (!show) return;

        popupText.text = "Detecting...";
        progressBar.value = detectionTimer / timeToLose;
    }

    void ShowCaught()
    {
        if (popup == null) return;

        popup.SetActive(true);
        popupText.text = "Caught!";
        progressBar.value = 1f;
    }

    void LateUpdate()
    {
        if (popup == null) return;

        popup.transform.position = transform.position + popupOffset;
        popup.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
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
        toPlayer.y = 0f; 
        
        distanceToPlayer = toPlayer.magnitude;

        if (distanceToPlayer > viewDistance) return false;

        if (distanceToPlayer > closeRange)
        {
            float angle = Vector3.Angle(transform.forward, toPlayer);
            if (angle > viewAngle * 0.5f) return false;
        }

        //Makes it so they cant see through walls
        Vector3 targetPos = player.position + Vector3.up * eyeHeight;
        Vector3 dir = targetPos - eyePos;
        if (Physics.Raycast(eyePos, dir.normalized, dir.magnitude, obstacleMask, QueryTriggerInteraction.Collide))
        {
            return false;
        }

        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;
        Gizmos.DrawRay(transform.position, left * viewDistance);
        Gizmos.DrawRay(transform.position, right * viewDistance);
        Gizmos.DrawWireSphere(transform.position, viewDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, closeRange);
    }


}