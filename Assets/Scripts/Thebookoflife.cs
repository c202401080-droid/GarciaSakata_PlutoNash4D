using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelPager : MonoBehaviour
{
    [Header("Pages (Add/Remove & Drag Panels Here)")]
    [SerializeField] private List<GameObject> panels = new List<GameObject>();
    [SerializeField] private int startingIndex = 0;

    [Header("Navigation Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button previousButton;

    [Header("Looping")]
    [SerializeField] private bool wrapAround = false;

    private int currentIndex;

    private void OnEnable()
    {
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextPanel);
        }

        if (previousButton != null)
        {
            previousButton.onClick.AddListener(PreviousPanel);
        }
    }

    private void OnDisable()
    {
        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(NextPanel);
        }

        if (previousButton != null)
        {
            previousButton.onClick.RemoveListener(PreviousPanel);
        }
    }

    private void Start()
    {
        if (panels.Count == 0)
        {
            return;
        }

        currentIndex = Mathf.Clamp(startingIndex, 0, panels.Count - 1);
        SetActivePanel(currentIndex);
    }

    public void NextPanel()
    {
        if (panels.Count == 0)
        {
            return;
        }

        int targetIndex = currentIndex + 1;

        if (targetIndex >= panels.Count)
        {
            if (!wrapAround)
            {
                return;
            }

            targetIndex = 0;
        }

        SetActivePanel(targetIndex);
    }

    public void PreviousPanel()
    {
        if (panels.Count == 0)
        {
            return;
        }

        int targetIndex = currentIndex - 1;

        if (targetIndex < 0)
        {
            if (!wrapAround)
            {
                return;
            }

            targetIndex = panels.Count - 1;
        }

        SetActivePanel(targetIndex);
    }

    public void SetActivePanel(int index)
    {
        if (panels.Count == 0 || index < 0 || index >= panels.Count)
        {
            return;
        }

        currentIndex = index;

        for (int i = 0; i < panels.Count; i++)
        {
            if (panels[i] != null)
            {
                panels[i].SetActive(i == currentIndex);
            }
        }
    }
}