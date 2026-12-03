using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loser : MonoBehaviour
{
    [Header("Keep Active")]
    [SerializeField] private List<GameObject> keepActiveObjects = new List<GameObject>();
    [SerializeField] private bool disableOnEnable = true;
    [SerializeField] private bool includeInactiveRoots = false;

    public void IsolateLoseView()
    {
        // Build a fast lookup set of objects to keep active, including their ancestors and children
        HashSet<GameObject> protectedObjects = new HashSet<GameObject>();

        // Always protect this GameObject and its parent chain so this script keeps running
        AddSelfAndAncestors(gameObject, protectedObjects);
        AddDescendants(gameObject.transform, protectedObjects);

        if (keepActiveObjects != null)
        {
            foreach (GameObject target in keepActiveObjects)
            {
                if (target == null) continue;
                AddSelfAndAncestors(target, protectedObjects);
                AddDescendants(target.transform, protectedObjects);
            }
        }

        // Disable root objects (and their children) in the active scene unless protected
        Scene activeScene = SceneManager.GetActiveScene();
        foreach (GameObject rootObj in activeScene.GetRootGameObjects())
        {
            if (rootObj == null) continue;

            if (!includeInactiveRoots && !rootObj.activeSelf)
            {
                continue;
            }

            DisableUnprotected(rootObj, protectedObjects);
        }
    }

    private void DisableUnprotected(GameObject obj, HashSet<GameObject> protectedObjects)
    {
        if (protectedObjects.Contains(obj))
        {
            // Keep this object active, but check its children individually
            foreach (Transform child in obj.transform)
            {
                if (child != null)
                {
                    DisableUnprotected(child.gameObject, protectedObjects);
                }
            }
            return;
        }

        obj.SetActive(false);
    }

    private void AddSelfAndAncestors(GameObject obj, HashSet<GameObject> set)
    {
        Transform current = obj.transform;
        while (current != null)
        {
            set.Add(current.gameObject);
            current = current.parent;
        }
    }

    private void AddDescendants(Transform root, HashSet<GameObject> set)
    {
        foreach (Transform child in root)
        {
            if (child == null) continue;
            set.Add(child.gameObject);
            AddDescendants(child, set);
        }
    }

    void OnEnable()
    {
        if (disableOnEnable)
        {
            IsolateLoseView();
        }
    }
}