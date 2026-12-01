using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GadgetPickup : MonoBehaviour
{
    private const float PickupDistance = 2f;
    private const int GadgetValue = 250;

    [SerializeField] private GameObject gadget;
    [SerializeField] private Text moneyText;
    [SerializeField] private Text pickupMessage;
    [SerializeField] private AudioSource pickupSound;

    private InputAction interact;
    private int money;

    private void Start()
    {
        interact = InputSystem.actions.FindAction("Player/Interact", throwIfNotFound: true);
    }

    // Check after PauseMenu.Update has handled Escape for this frame.
    private void LateUpdate()
    {
        if (Time.timeScale == 0f || !gadget.activeSelf || !interact.WasPressedThisFrame())
            return;

        if (Vector3.Distance(transform.position, gadget.transform.position) > PickupDistance)
            return;

        gadget.SetActive(false);
        money += GadgetValue;
        moneyText.text = $"Money: ${money}";
        pickupSound.Play();
        StartCoroutine(ShowPickupMessage());
    }

    private IEnumerator ShowPickupMessage()
    {
        pickupMessage.text = $"Stole Wonky Scanner (+{GadgetValue})";
        pickupMessage.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(2f);
        pickupMessage.gameObject.SetActive(false);
    }
}
