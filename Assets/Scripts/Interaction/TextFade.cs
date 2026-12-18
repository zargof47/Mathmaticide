using UnityEngine;
using TMPro;

public class TextFade : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;

    private bool fadeIn = false;
    private bool fadeOut = false;

    public void ShowUI()
    {
        fadeIn = true;
    }
    public void HideUI()
    {
        fadeOut = true;
    }

    private void Update()
    {
        if (fadeIn)
        {
            if (text.alpha < 1f)
            {
                text.alpha += Time.deltaTime;
                if (text.alpha >= 1f)
                {
                    fadeIn = false;
                }
            } 
        }

        if (fadeOut)
        {
            if (text.alpha >= 0f)
            {
                text.alpha -= Time.deltaTime;
                if (text.alpha <= 0f)
                {
                    fadeOut = false;
                }
            }
        }
    }
}
