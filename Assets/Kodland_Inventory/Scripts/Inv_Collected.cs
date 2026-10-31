using UnityEngine;

public class Inv_Collected : MonoBehaviour
{
    public string itemName;
    public Sprite image;
    private Inv_Inventory inventory;
    


    private void Start()
    {
        inventory = FindObjectOfType<Inv_Inventory>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            
            inventory.AddItem(image, itemName, gameObject);

            
            if (transform.parent != null)
            {
                transform.parent.gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }

}
