using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scriptCamera : MonoBehaviour
{
    public Transform target;
    public float offSetY = 3f;
    public float minX = -10f;

    void Start()
    {
        if (target == null)
        {
            target = FindObjectOfType<scriptWoody>()?.transform;
        }

        if (target == null)
        {
            GameObject woodyObject = GameObject.Find("woody");
            if (woodyObject != null)
            {
                target = woodyObject.transform;
            }
        }

        if (target == null)
        {
            GameObject playerObject = GameObject.FindWithTag("Player");
            if (playerObject != null)
            {
                target = playerObject.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        float desiredX = Mathf.Max(target.position.x, minX);
        transform.position = new Vector3(desiredX, target.position.y + offSetY, -10f);
    }
}
