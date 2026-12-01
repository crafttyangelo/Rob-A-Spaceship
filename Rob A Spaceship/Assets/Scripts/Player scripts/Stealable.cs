using UnityEngine;
using UnityEngine.UI;

public class Stealable : MonoBehaviour
{
    //how long the player holds E to steal
    public float holdTime = 3f;
    //How much money the object is worth
    public int moneyValue = 500;
    //Key to hold to steal
    private KeyCode stealKey = KeyCode.E;
    //Starting cash
    public static int totalMoney = 0;
    //start of timer
    private float holdTimer = 0f;

    private bool playerIsNear = false;
    //popup setup
    [SerializeField] private Vector3 popupOffset = new Vector3(0f, 1f, 1.5f);

    [SerializeField] private GameObject popup;

    [SerializeField] private Slider progressBar;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
            ShowPopup(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
            holdTimer = 0f;
            ShowPopup(false);
            UpdateBar(0f);
        }
    }

    void Update()
    {
        if (!playerIsNear) return;

        if (Input.GetKey(stealKey))
        {
            holdTimer += Time.deltaTime;
            UpdateBar(holdTimer / holdTime);

            if (holdTimer >= holdTime)
            {
                Steal();
            }
        }
        else
        {
            holdTimer = 0f;
            UpdateBar(0f);
        }
    }

    void Steal()
    {
        totalMoney += moneyValue;
        Destroy(gameObject);
    }

    #region Popup

    void Start()
    {
        ShowPopup(false);
    }

        void ShowPopup(bool show)
    {
        if (popup != null) popup.SetActive(show);
    }

    void UpdateBar(float value)
    {
        if (progressBar != null) progressBar.value = value;
    }

    void LateUpdate()
    {
        if (popup == null) return;

        popup.transform.position = transform.position + popupOffset;

        popup.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    #endregion
}
