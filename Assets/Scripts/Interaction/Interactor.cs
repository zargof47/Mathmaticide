using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

interface Interactable
{
    public void Interact();
    public void Hover();
}

public class Interactor : MonoBehaviour
{
    public Transform interactorSource;
    public float interactRange;
    public TextMeshProUGUI interactText;

    private float targetAlpha = 0f;

    void Update()
    {
        targetAlpha = 0f;
        
        Ray ray = new Ray(interactorSource.position, interactorSource.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            if (hit.collider.gameObject.TryGetComponent(out Interactable interactObj))
            {
                interactText.alpha = 1f;
                interactObj.Hover();
                if (Input.GetKeyDown(KeyCode.E))
                {
                    Debug.Log("Grabbed");
                    interactObj.Interact();
                }
            }
        }

        StartCoroutine(FadeE());
    }

    IEnumerator FadeE()
    {
        FadeText2();
        yield return new WaitForSeconds(1f);
    }
    private void FadeText2()
    {
        interactText.alpha = Mathf.MoveTowards(interactText.color.a, targetAlpha, .5f * Time.deltaTime);
    }
}
