using UnityEngine;

public class Space_interactions : MonoBehaviour
{



    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Croissant_space"))
        {
            Debug.Log("heeheehee haaa");

        }
    }

    void Update()
    {
        
    }
}
