using TMPro;
using UnityEngine;

public class ButtonHover : MonoBehaviour
{
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private string defaultLabel = "PLAY";
    [SerializeField] private string hoverLabel = "> PLAY";

    private void Awake()
    {
        if (buttonText == null)
        {
            buttonText = GetComponentInChildren<TMP_Text>();
        }

        SetDefaultText();
    }

    public void SetHoverText()
    {
        if (buttonText != null)
        {
            buttonText.text = hoverLabel;
        }
    }

    public void SetDefaultText()
    {
        if (buttonText != null)
        {
            buttonText.text = defaultLabel;
        }
    }
}