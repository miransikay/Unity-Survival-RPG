using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegrowTree : MonoBehaviour
{
    public int dayOfRegrowth;

    public bool growthLock = false;

    public string treePrefabName = "15ChoppableTree"; // Default value

    private void Update()
    {
        if (TimeManager.Instance.dayInGame == dayOfRegrowth && growthLock == false) 
        {
            growthLock = true;
            RegrowNewTree();
        }
    }

    private void RegrowNewTree()
    {
        DisplaceLogs();

        gameObject.SetActive(false);

        GameObject newTree = Instantiate(Resources.Load<GameObject>(treePrefabName),
            new Vector3(transform.position.x, transform.position.y-2, transform.position.z),
            Quaternion.Euler(0, 0, 0));

        // Making new tree to be a child of [Tree] object
        newTree.transform.SetParent(transform.parent);

        // Destroy old tree stump
        Destroy(gameObject);
    }

    private void DisplaceLogs()
    {
        foreach (Transform child in gameObject.transform)
        {
            if (child.name == "Log")
            {
                child.transform.SetParent(transform.parent);
            }
        }
    }

}
