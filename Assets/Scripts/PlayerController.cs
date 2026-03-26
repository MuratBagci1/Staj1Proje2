using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    Vector3 touchStr;
    Vector3 touchEnd;
    [SerializeField] float diff;
    [SerializeField] float sensitivity;
    bool isPaused;

    [SerializeField] Transform scaleObj;
    [SerializeField] Vector3 defaultScale;
    [SerializeField] Camera UICamera;

    private void Awake()
    {
        MenuManager.OnPauseGame += CheckPause;
        LevelManager.instance.OnLoad += DefaultScale;
    }

    // Start is called before the first frame update
    private void FixedUpdate()
    {
        if(Input.GetMouseButtonDown(0))
        {
            MouseButtonDown();
        }
        if(Input.GetMouseButton(0))
        {
            MouseButtonHold();
        }
        if(Input.GetMouseButtonUp(0))
        {
            MouseButtonUp();
        }
    }

    void MouseButtonDown()
    {
        touchStr = UICamera.ScreenToWorldPoint(Input.mousePosition);
    }
    void MouseButtonHold()
    {
        touchEnd = UICamera.ScreenToWorldPoint(Input.mousePosition);
        diff = touchEnd.y - touchStr.y;
        touchStr = touchEnd;
        ScaleJelly(diff);
    }

    void MouseButtonUp()
    {
        touchStr = Vector3.zero;
        touchEnd = Vector3.zero;
        diff = 0;
    }

    private void ScaleJelly(float diff)
    {
        if(!isPaused)
        {
            Vector3 currentScale = scaleObj.localScale;

            float newScaleY = Mathf.Min(6f, Mathf.Max(1f, currentScale.y + sensitivity * diff));
            float newScaleX = MathF.Min(6f, Mathf.Max(1f, currentScale.x - sensitivity * diff));

            float scaleChange = newScaleY - currentScale.y;
            scaleObj.position += new Vector3(0, scaleChange / 2f, 0);

            scaleObj.localScale = new Vector3(newScaleX, newScaleY, currentScale.z);
        }
    }

    void DefaultScale()
    {
        diff= 0;
        scaleObj.localScale = defaultScale;
    }

    void CheckPause(bool paused)
    {
        if (paused)
        {
            isPaused = true;
        }
        else
        {
            isPaused = false;
        }
    }
}
