using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using UnityEngine;

public class Jelly : MonoBehaviour
{
    //[SerializeField] List<ICorner> turnPoints;
    UnityEngine.Vector3 velocity;    
    [SerializeField] Transform nextTurnPoint;
    TurnPoint.Direction facedDirection;

    [SerializeField] int feverCounter;
    [SerializeField] int feverTreshold; 
    [SerializeField] int feverDuration;
    [SerializeField] UnityEngine.Vector3 feverOffset;
    [SerializeField] UnityEngine.Vector3 feverForce;

    //[SerializeField] float feverVelocity;
    //[SerializeField] UnityEngine.Vector3 jellyDefaultRotation;
    //[SerializeField] UnityEngine.Vector3 jellyDefaultPosition;

    [SerializeField] UnityEngine.Vector3 initialPosition;

    Rigidbody rb;
    UnityEngine.Vector3 pushForce;
    [SerializeField] float recoveryTime;
    public bool pushed;
    [SerializeField] public bool isFever;
    [SerializeField] public bool isHit;

    public Action<float> TurnCamera;
    public Action<float> OnFever;


    [SerializeField] float speed;

    public float Speed
    {
        get
        {
            return speed;
        }
        set
        {
            speed = value;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        //TurnPoint.AddToList += AddCorner; 
        TurnPoint.GiveDirection += SetDirection;
        Empty.IncreaseFever += TrackFever;
        Particle.IncreaseFever += TrackFever;

        velocity = transform.forward * speed;
    }

    private void Start()
    {
        LevelManager.instance.OnLoad += RestartPosition;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.velocity = velocity;
        pushForce = transform.forward * (-speed);
    }

    private void OnTriggerEnter(Collider other)
    {        
        other.GetComponent<ICorner>()?.OnCornerInteracted(RotateJelly);
        other.gameObject.GetComponent<IInteractable>()?.OnInteractEnter(this);
        Debug.Log("OnCollisionEnter");
    }

    private void OnTriggerExit(Collider other)
    {
        other.gameObject.GetComponent<IInteractable>()?.OnInteractExit(this);
    }

    void RestartPosition()
    {
        facedDirection = TurnPoint.Direction.Straight;
        transform.localPosition = initialPosition;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionX;
    }

    private void SetDirection(TurnPoint.Direction direction)
    {
        facedDirection = direction;
    }

    private void RotateJelly(UnityEngine.Vector3 vector, Transform targetTransform)
    {
        TurnCamera?.Invoke(vector.y);
        transform.Rotate(vector);
        velocity = transform.forward * speed;
        if(facedDirection == TurnPoint.Direction.Straight)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionX;
        }
        else
        {  
            rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        }
        transform.position = new UnityEngine.Vector3(targetTransform.position.x, transform.position.y, targetTransform.position.z);
    }    

    //yarýn bakýlacak
    public void PushBack()
    {
        Debug.Log("Pushback çalýþtý");
        rb.AddForce(pushForce * 25f, ForceMode.Impulse); //lerp ile dene
        StartCoroutine(RecoverPushBack());
    }

    IEnumerator RecoverPushBack()
    {
        yield return new WaitForSeconds(recoveryTime);
        rb.velocity = velocity;
    }
    
    void TrackFever(bool condition)
    {
        if (condition && !isHit)
        {
            feverCounter++;
            if (feverCounter >= feverTreshold)
            {
                Fever();
                feverCounter = 0;
            }
        }
        else if (!condition)
        {
            feverCounter = 0;
            isHit = true;
            StartCoroutine(RecoverHit());
        }
    }

    IEnumerator RecoverHit()
    {
        yield return new WaitForSeconds(1f);
        isHit = false;
    }
    private void Fever()
    {
        isFever = true;
        OnFever?.Invoke(0.75f);
        Speed = 25;
        velocity = transform.forward * speed;
        rb.AddForce(feverForce, ForceMode.Impulse);
        StartCoroutine(EndFever());
    }

    IEnumerator EndFever()
    {
        yield return new WaitForSeconds(feverDuration);
        isFever = false; 
        OnFever?.Invoke((4f/3f));
        Speed = 10;
        velocity = transform.forward * speed;

    }

    public void Fall()
    {
        velocity = transform.up * (-speed);
        StartCoroutine(Lose());
    }

    IEnumerator Lose()
    {
        yield return new WaitForSeconds(0.75f);
        MenuManager.instance.LosePopUp();
    }
}
