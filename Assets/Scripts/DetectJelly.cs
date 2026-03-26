using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectJelly : MonoBehaviour
{
    public static Action<Transform> OnBarrierDetect;
    private void OnTriggerEnter(Collider other)
    {
        other.transform.parent.GetComponent<Projection>().GetBarrier(transform);
    }

    private void OnTriggerExit(Collider other)
    {
        other.transform.parent.GetComponent<Projection>().SetProjection();
    }
}
