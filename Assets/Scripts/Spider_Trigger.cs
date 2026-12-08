using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spider_Trigger : MonoBehaviour
{
    public Rigidbody rb;
    Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponentInParent<Rigidbody>();
        anim = GetComponentInParent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Wall"))
        {



            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, 180f, 0f));

        }
        if (other.gameObject.CompareTag("Player"))
        {
            anim.SetBool("attack", true);
            other.gameObject.GetComponent<CharacterMovement>().oxygen -= 20;
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            anim.SetBool("attack", false);
        }
    }
}