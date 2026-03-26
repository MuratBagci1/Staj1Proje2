using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gravity : MonoBehaviour, IInteractable
{
    public void OnInteractEnter(Jelly jelly)
    {
        jelly.Fall();
    }

    public void OnInteractExit(Jelly jelly)
    {
    }
}
