using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projection : MonoBehaviour
{
    [SerializeField] Transform transformBody;
    [SerializeField] Transform transformShadow;
    [SerializeField] Transform transformProjection;
    Vector3 transformDiff;

    Transform nextBarrier;
    int counter = 0;
    TurnPoint.Direction facedDirection;

    private void Awake()
    {
        TurnPoint.GiveDirection += SetDirection;
    }

    private void SetDirection(TurnPoint.Direction direction)
    {
        facedDirection = direction;
    }

    private void Start()
    {
        SetProjection();
    }

    public void GetBarrier(Transform transform)
    {
        nextBarrier = transform;
    }

    public void SetProjection()
    {
        nextBarrier = transformBody;
    }

    private void FixedUpdate()
    {
        ScaleShadow();
        AdjustNextBarrier();
    }

    private void AdjustNextBarrier()
    {
        Project();
    }

    void ScaleShadow()
    {
        transformDiff = transformProjection.position - transformBody.position;
        if (facedDirection == TurnPoint.Direction.Straight)
        {
            transformShadow.localPosition = new Vector3(0, 0, transformDiff.z / 2);
            transformShadow.localScale = new Vector3(1, 1, transformDiff.z);
        }
        else
        {
            transformShadow.localPosition = new Vector3(0, 0, - transformDiff.x / 2);
            transformShadow.localScale = new Vector3(1, 1, transformDiff.x);
        }        
    }

    void Project()
    {
        if(nextBarrier == transformBody)
        {
            transformProjection.position = new Vector3(nextBarrier.position.x, nextBarrier.position.y, nextBarrier.position.z);
        }
        else if (facedDirection == TurnPoint.Direction.Straight)
        {
            transformProjection.position = new Vector3(transformProjection.position.x, transformProjection.position.y, nextBarrier.position.z - 1);
        }
        else
        {
            transformProjection.position = new Vector3(nextBarrier.position.x + 1, transformProjection.position.y, transformProjection.position.z);
        }
    }
}
