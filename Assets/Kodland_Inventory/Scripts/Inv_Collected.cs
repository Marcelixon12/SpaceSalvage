using UnityEngine;

public class Inv_Collected : MonoBehaviour
{
    public string itemName;
    public Sprite image;
    private Inv_Inventory inventory;
    


    private void Awake()
    {
        inventory = FindObjectOfType<Inv_Inventory>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && other.gameObject.GetComponent<CharacterMovement>().ePressed)
        {
            if (inventory == null)
                inventory = FindObjectOfType<Inv_Inventory>(true);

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
