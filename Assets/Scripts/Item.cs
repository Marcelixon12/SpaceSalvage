using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private Outline script;
    public GameObject icon;

    private void Update()
    {
        icon.transform.rotation = Quaternion.LookRotation(Camera.main.transform.forward);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameObject.GetComponent<Outline>().enabled = true;
            icon.SetActive(true);
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameObject.GetComponent<Outline>().enabled = false;
            icon.SetActive(false);
        }
    }
}
