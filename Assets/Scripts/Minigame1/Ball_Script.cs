using System.Collections;
using UnityEngine;

public class Ball_Script : MonoBehaviour
{
    public float throwforce = 400f;

    bool Holding = false;
    float MaxDistance = 3f;
    float distance;

    TempParent_Script TempParent;
    Rigidbody rb;
    AudioSource ballsound;
    public AudioClip ping;
    public AudioClip ping2;
    SphereCollider scol;

    Vector3 objectpos;

    void Start()
    {
        scol = GetComponent<SphereCollider>();
        ballsound = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        TempParent = TempParent_Script.Instance;
    }

    void Update()
    {
        if (Holding)
        {
            Hold();
        }

    }

    private void OnMouseDown()
    {
        if (TempParent != null)
        {
            distance = Vector3.Distance(this.transform.position, TempParent.transform.position);
            if (distance <= MaxDistance)
            {
                Holding = true;
                rb.useGravity = false;
                rb.detectCollisions = true;

                this.transform.SetParent(TempParent.transform);
            }
        }
    }

    private void OnMouseUp()
    {
        Drop();
    }
    //private void OnMouseExit()
    //{
    //    Drop();
    //}

    void Hold()
    {
        distance = Vector3.Distance(this.transform.position, TempParent.transform.position);
        this.transform.position = TempParent.transform.position;
        if (distance >= MaxDistance)
        {
            Drop();
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        

        if (Input.GetMouseButtonDown(1))
        {
            rb.AddForce(TempParent.transform.forward * throwforce);
            Drop();
        }
    }
    void Drop()
    {
        if (Holding)
        {
            Holding = false;
            objectpos = this.transform.position;
            this.transform.position = objectpos;
            this.transform.SetParent(null);
            rb.useGravity = true;
        }
    }


    public void Explode()
    {
        ballsound.PlayOneShot(ping, 1.0f);
        StartCoroutine(Slowblow());
        Destroy(scol);
    }

    public void Explodewrong()
    {
        ballsound.PlayOneShot(ping2, 1.0f);
        StartCoroutine(Slowblow());
        Destroy(scol);
    }
    public IEnumerator Slowblow()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
        
    }
}
