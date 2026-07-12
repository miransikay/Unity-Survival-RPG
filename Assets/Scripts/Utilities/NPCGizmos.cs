using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCGizmoz : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        Gizmos.color =Color.red;
        Gizmos.DrawWireSphere(transform.position,2f);

        Gizmos.color =Color.blue;
        Gizmos.DrawWireSphere(transform.position,18f);

        Gizmos.color =Color.green;
        Gizmos.DrawWireSphere(transform.position,21f);

    }
}
