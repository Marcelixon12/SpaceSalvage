using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsertManager : MonoBehaviour
{
    public GameObject[] inserts;
    public GameObject[] cores;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        InsertsUpdate();
    }
    void InsertsUpdate()
    {
        
            
            inserts[0].SetActive(true);

            
            for (int i = 1; i < inserts.Length; i++)
                inserts[i].SetActive(false);

            
            for (int i = 0; i < cores.Length; i++)
            {
                if (cores[i].activeSelf)
                {
                    if (i + 1 < inserts.Length)
                        inserts[i + 1].SetActive(true);
                }
            }
        
    }
}
