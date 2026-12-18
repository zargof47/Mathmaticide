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

    void FixedUpdate()
    {
        targetAlpha = 0f;
        Ray ray = new Ray(interactorSource.position, interactorSource.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            if (hit.collider.gameObject.TryGetComponent(out Interactable interactObj))
            {
                interactText.alpha = 1f;
                StartCoroutine(FadeText2(targetAlpha));
                interactObj.Hover();
                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactObj.Interact();
                }
            }
        }
    }

    IEnumerator FadeText2(float alpha)
    {
        yield return new WaitForSeconds(1f);
        interactText.alpha = Mathf.MoveTowards(interactText.color.a, alpha, .5f * Time.deltaTime);
    }
}
