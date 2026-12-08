using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class Drone : MonoBehaviour
{
    Rigidbody rb;
    public float speed = 3f;
    public GameObject flash;
    public static bool isAttacking = false;
    public CameraController cam;
    public Transform playerCam;
    public GameObject laserLight;
    AudioSource a;
    public AudioClip laserLoading;
    public AudioClip laserShoot;
    public LineRenderer laser;
    public GameObject player;
    public PostProcessVolume cameraVolume; 
    private Vignette vignetteEffect;
    private ChromaticAberration chromaticEffect;
    bool canShoot = false;
    Rigidbody playerRb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        a = GetComponent<AudioSource>();
        cameraVolume = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<PostProcessVolume>();
        cameraVolume.profile.TryGetSettings(out vignetteEffect);
        cameraVolume.profile.TryGetSettings(out chromaticEffect);
        player = GameObject.FindGameObjectWithTag("Player");
        
        playerCam = GameObject.FindGameObjectWithTag("MainCamera").transform;
        cam = playerCam.GetComponent<CameraController>();
        playerRb = player.GetComponent<Rigidbody>();
    }

    void Update() 
    {   
        if (!isAttacking && canShoot)
        {
            StartCoroutine(DroneAttackSequence());
        }
    }

    private void FixedUpdate()
    {
        if (!isAttacking)
            rb.MovePosition(transform.position + transform.forward * speed * Time.fixedDeltaTime);
    }
    IEnumerator DroneAttackSequence()
    {
        isAttacking = true;

        player.GetComponent<CharacterMovement>().droneAttack = false;
        playerRb.constraints = RigidbodyConstraints.FreezeAll;


        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        cam.enabled = false;

        float lookDuration = 5f;
        float lookTime = 0f;

        Quaternion startRotation = playerCam.rotation;

        
        Vector3 directionToDrone = (transform.position - playerCam.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(directionToDrone);
        while (lookDuration > lookTime)
        {
            lookTime += Time.deltaTime;

            float progress = lookTime / lookDuration;

            playerCam.rotation = Quaternion.Slerp(startRotation, targetRotation, progress);

            yield return null;
        }
        playerCam.rotation = targetRotation;

        yield return new WaitForSeconds(0.5f); 

        laserLight.SetActive(true);
        a.PlayOneShot(laserLoading);
        a.pitch = Random.Range(1f, 1.5f);

        yield return new WaitForSeconds(2f);

        
        Vector3 startPoint = transform.position + Vector3.down * 0.2f;

        
        Vector3 endPoint = playerCam.position + Vector3.down * 0.3f;

        
        laser.SetPosition(0, startPoint);
        laser.SetPosition(1, endPoint);
        laser.enabled = true;
        a.PlayOneShot(laserShoot);
        if (player.GetComponent<CharacterMovement>().inv.HasItem("GeneratorCore"))
        {
            player.GetComponent<CharacterMovement>().inv.RemoveItem("GeneratorCore");
            player.GetComponent<CharacterMovement>().SpawnNewCore();
        }
        else
        {
            player.GetComponent<CharacterMovement>().oxygen -= 10f;
        }



        yield return new WaitForSeconds(0.15f);
        laser.enabled = false;
        laserLight.SetActive(false);
        player.transform.rotation = Quaternion.Euler(0f, playerCam.eulerAngles.y, 0f);
        playerCam.localRotation = Quaternion.Euler(playerCam.localEulerAngles.x, 0f, 0f);

        cam.enabled = true;
        playerRb.constraints &= ~RigidbodyConstraints.FreezePosition;
        vignetteEffect.intensity.value = 0.8f;
        chromaticEffect.intensity.value = 1.0f;

       
        float fadeDuration = 4f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / fadeDuration;

            vignetteEffect.intensity.value = Mathf.Lerp(0.8f, 0f, progress); 
            chromaticEffect.intensity.value = Mathf.Lerp(1.0f, 0f, progress);

            yield return null;
        }


        
        yield return new WaitForSeconds(3.0f); 

        isAttacking = false;
        player.GetComponent<CharacterMovement>().droneAttack = false;

        yield return new WaitForSeconds(8.0f);
        

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            canShoot = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            canShoot = false;
        }
    }
}
    
