using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Empty : MonoBehaviour, IInteractable
{
    Barrier parent;

    public static Action<bool> IncreaseFever;

    private void Start()
    {
        parent = transform.GetComponentInParent<Barrier>();
    }

    public void OnInteractEnter(Jelly jelly)
    {
        if(jelly.isFever)
        {
            parent.OnBreakParticles?.Invoke(); 
        }
        else
        {

            IncreaseFever?.Invoke(true);
        }
    }

    public void OnInteractExit(Jelly jelly)
    {
    }
}
