using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Particle : MonoBehaviour, IInteractable
{
    Barrier parent;
    BoxCollider collider;
    MeshRenderer renderer;
    [SerializeField] Material greenMatter;
    [SerializeField] float fadeDuration;

    Color color;
    public float fadeDelay;
    private float timeElapsed = 0;

    Rigidbody rb;
    [SerializeField] Jelly jelly;

    public static Action<bool> IncreaseFever;

    private void Start()
    {
        collider = GetComponent<BoxCollider>();
        renderer = GetComponent<MeshRenderer>();
        parent = transform.GetComponentInParent<Barrier>();
        parent.OnBreakParticles += Blow;
    }

    public void OnInteractEnter(Jelly jelly)
    {
        if (jelly.isFever)
        {
            parent.OnBreakParticles?.Invoke();
        }
        else if (!jelly.pushed)
        {
            jelly.PushBack();
            IncreaseFever?.Invoke(false);
            jelly.pushed = true;            
        }

        Blow();
    }

    public void OnInteractExit(Jelly jelly)
    {
        Debug.Log("Particle exit");
        jelly.pushed = false;
        collider.enabled = false;
    }

    private void Blow()
    {
        gameObject.AddComponent<Rigidbody>();
        rb = gameObject.GetComponent<Rigidbody>();
        rb.velocity = transform.forward * (5);

        renderer.material = greenMatter;
        color = renderer.material.color;

        StartCoroutine(FadeAway());
        //engellerin prefableri düzenlendikten sonra düzenlenecek!
        //rb.AddForce(new Vector3((transform.localPosition.x + 1) * 5, transform.localPosition.y, (transform.localPosition.z + 1) * 5), ForceMode.Impulse);

    }

    IEnumerator FadeAway()
    {
        yield return new WaitForSeconds(fadeDelay);
        renderer.material.color = new Color(color.r, color.g, color.b, 0);
        while (timeElapsed < fadeDuration)
        {
            timeElapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(color.a, 0, timeElapsed / fadeDuration);
            renderer.material.color = new Color(color.r, color.g, color.b, newAlpha);

            yield return null;
        }
        gameObject.SetActive(false);
    }
}
