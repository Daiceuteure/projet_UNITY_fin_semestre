using UnityEngine;


public class Space_interactions : MonoBehaviour
{
    public DialogueData _data;

    void Start()
    {
       
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("heeheehee haaa");
            if (DialogueManager.Instance)
            {
                DialogueManager.Instance.StartDialogue(_data);
            }
        }
    }

    void Update()
    {
        
    }

    
}
