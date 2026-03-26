using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class SlideCalculator : MonoBehaviour
{
    Transform finish;
    [SerializeField] Transform jelly;
    Slider slider;

    float totalDistance;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        FinishLine.OnLevelInstantiated += GetFinishLine;
    }

    private void GetFinishLine(Transform transform)
    {
        finish = transform;
    }

    void Start()
    {
        totalDistance = Vector3.Distance(jelly.position, finish.position);
    }

    void FixedUpdate()
    {
        float currentDistance = Vector3.Distance(jelly.position, finish.position);
        float percentage = 1 - (currentDistance / totalDistance);
        percentage = Mathf.Clamp01(percentage);

        Debug.Log("Slider Percentage: " + percentage);

        slider.value = percentage;
    }
}
