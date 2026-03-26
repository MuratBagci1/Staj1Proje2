using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class FollowObject : MonoBehaviour
{
    [SerializeField] Transform followObj;

    [SerializeField] Vector3 offset;
    [SerializeField] Vector3 normalOffset;
    [SerializeField] Vector3 feverOffset;
    [SerializeField] float lerpTime;

    [SerializeField] ICorner point;
    Jelly jelly;

    Quaternion targetRotation;

    private void Awake()
    {
        MenuManager.SendRotation += TurnCamera;
        MenuManager.SendOffset += PositionCamera;
        jelly = followObj.GetComponent<Jelly>();
        jelly.TurnCamera += TurnCamera;
        jelly.OnFever += PositionCamera;
    }
    private void TurnCamera(float degree)
    {
        //DOTween ile smoothlaþtýr
        targetRotation = Quaternion.Euler(0, degree, 0) * transform.rotation;
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f);
        //transform.RotateAround(followObj.position, Vector3.up, degree);
        //Quaternion rotation = Quaternion.Euler(0, degree, 0);
        //offset = rotation * offset;
    }

    private void PositionCamera(float multiplier)
    {
        offset = offset * multiplier;
    }

    private void Follow()
    {
        transform.position = Vector3.Lerp(transform.position, followObj.position + followObj.rotation * offset, lerpTime);
        transform.LookAt(followObj.position);
    }

    private void FixedUpdate()
    {
        //Kamera pozisyonunu ayarla
        Follow();
    }
}
