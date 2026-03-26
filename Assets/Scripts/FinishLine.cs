using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishLine : MonoBehaviour, IInteractable
{
    public static Action OnFinishLine;

    public static Action<Transform> OnLevelInstantiated;

    private void Awake()
    {
        OnLevelInstantiated?.Invoke(transform);
    }

    public void OnInteractEnter(Jelly jelly)
    {
        OnFinishLine?.Invoke();
        gameObject.SetActive(false);
    }

    public void OnInteractExit(Jelly jelly)
    {
    }
}
