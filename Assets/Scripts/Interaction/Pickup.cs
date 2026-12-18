using UnityEngine;
using TMPro;

public class InteractTest : MonoBehaviour, Interactable
{
    [Header("Object Reference")]
    [SerializeField] private GameObject obj;

    [Header("Text")]
    [SerializeField] private string hoverText;
    public TextMeshProUGUI interactText;

    public void Interact()
    {
        //Debug.Log("Grabbed");
        interactText.CrossFadeAlpha(0f, 1f, true);

        obj.SetActive(true);
        gameObject.SetActive(false);
    }

    public void Hover()
    {
        interactText.text = hoverText;
    }

    void Start()
    {
        interactText.text = string.Empty;
    }

}
