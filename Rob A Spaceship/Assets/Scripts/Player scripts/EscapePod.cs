using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class EscapePod : MonoBehaviour
{
    public float holdTime = 3f;
    private KeyCode escapeKey = KeyCode.E;
    public string winSceneName = "Win Screen";
    public Animator transition;
    private float holdTimer = 0f;
    private bool playerIsNear = false;
    private bool isEscaping = false;

    [SerializeField] private GameObject popup;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private Vector3 popupOffset = new Vector3(0f, 1f, 1.5f);

    void Start()
    {
        ShowPopup(false);
    }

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
        if (!playerIsNear || isEscaping) return;

        if (Stealable.totalMoney < MoneyDisplay.MoneyGoal)
        {
            popupText.text = "Need $" + (MoneyDisplay.MoneyGoal - Stealable.totalMoney) + " more";
            holdTimer = 0f;
            UpdateBar(0f);
            return;
        }

        popupText.text = "Hold E to escape";

        if (Input.GetKey(escapeKey))
        {
            holdTimer += Time.deltaTime;
            UpdateBar(holdTimer / holdTime);

            if (holdTimer >= holdTime)
            {
                isEscaping = true;
                StartCoroutine(Escape());
            }
        }
        else
        {
            holdTimer = 0f;
            UpdateBar(0f);
        }
    }

    void LateUpdate()
    {
        if (popup == null) return;

        //keep the popup above the pod and flat to the camera
        popup.transform.position = transform.position + popupOffset;
        popup.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    IEnumerator Escape()
    {
        if (transition != null)
        {
            transition.SetTrigger("Start");
            yield return new WaitForSeconds(1);
        }

        SceneManager.LoadScene(winSceneName);
    }

    void ShowPopup(bool show)
    {
        if (popup != null) popup.SetActive(show);
    }

    void UpdateBar(float value)
    {
        if (progressBar != null) progressBar.value = value;
    }
}