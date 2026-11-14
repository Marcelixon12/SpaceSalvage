using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Charger : MonoBehaviour
{
    public int batteryInMagazine = 100;

    public int chargeSpeed = 5;
    public float holdTime = 3;
    public float timer = 0;
    public Vector3 oldPosition;
    public Quaternion oldRotation;
    bool saved = false; // DODANE

    void Start()
    {

    }

    void Update()
    {

    }

    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Flashlight flashlight = other.gameObject.GetComponentInChildren<Flashlight>();
            Transform flashlightTransform = other.transform.Find("Main Camera/Player_Arms/Arm/Flashlight");

            if (flashlight != null && batteryInMagazine > 0 && flashlight.battery < 100 && flashlightTransform != null)
            {
                if (Input.GetKey(KeyCode.E))
                {
                    
                    if (!saved)
                    {
                        oldPosition = flashlightTransform.localPosition;
                        oldRotation = flashlightTransform.localRotation;
                        saved = true;
                    }

                    flashlightTransform.position = gameObject.transform.position;
                    flashlightTransform.rotation = Quaternion.Euler(0f, -5f, 0f);
                    timer += Time.deltaTime;

                    if (timer >= holdTime)
                    {
                        int neededEnergy = 100 - flashlight.battery;
                        timer = 0;
                        if (batteryInMagazine >= neededEnergy)
                        {
                            flashlight.battery += neededEnergy;
                            batteryInMagazine -= neededEnergy;
                        }
                        else
                        {
                            flashlight.battery += batteryInMagazine;
                            batteryInMagazine = 0;
                        }
                        Restore(flashlightTransform); 
                    }
                }
                else if (saved) 
                {
                    timer = 0f;
                    Restore(flashlightTransform);
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Transform flashlightTransform = other.transform.Find("Main Camera/Player_Arms/Arm/Flashlight");
            timer = 0f;
            if (saved && flashlightTransform != null) 
            {
                Restore(flashlightTransform);
            }
        }
    }

    
    void Restore(Transform flashlightTransform)
    {
        flashlightTransform.localPosition = oldPosition;
        flashlightTransform.localRotation = oldRotation;
        saved = false;
    }
}