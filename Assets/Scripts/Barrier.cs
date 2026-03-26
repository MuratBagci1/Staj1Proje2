using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Barrier : MonoBehaviour
{

    public static Action<Transform> AddToList;
    public Action OnBreakParticles;

    private void Awake()
    {
        AddToList?.Invoke(transform);
    }
}
