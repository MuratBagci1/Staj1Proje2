using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnPoint : MonoBehaviour, ICorner
{
    //public static Action<ICorner> AddToList;

    public static Action<Direction> GiveDirection;

    [SerializeField] public Direction direction;
    [SerializeField] public Vector3 rotation;

    [SerializeField] public Vector3 Rotation
    {
        get
        {
            return rotation;
        }
        set
        {
            rotation = value;
        }
    }

    private void Awake()
    {
        //AddToList?.Invoke(this);
    }

    public void OnCornerInteracted(Action<Vector3, Transform> callback)
    {
        GiveDirection?.Invoke(direction);
        callback?.Invoke(Rotation, transform);
    }

    public enum Direction
    {
        Straight,
        Left,
        Right
    }

}
