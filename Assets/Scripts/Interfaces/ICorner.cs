using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICorner
{
    //public Action<ICorner> OnTurn { get; }
    //public Vector3 Rotation { get; set; }
    //public Vector3 Velocity { get; set; }


    public void OnCornerInteracted(Action<Vector3, Transform> callback);
}
