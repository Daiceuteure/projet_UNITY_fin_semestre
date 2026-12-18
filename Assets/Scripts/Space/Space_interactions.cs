using UnityEngine;
using UnityEngine.InputSystem;


public class Space_interactions : MonoBehaviour
{
    public DialogueData _data;
    private InputAction _pass_dialogue;

    //variables pour afficher ou non les textes

    private bool _was_triggered = false;

    void Start()
    {
        _pass_dialogue = InputSystem.actions.FindAction("Interact");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && _was_triggered == false)
        {
            Debug.Log("heeheehee haaa");
            if (DialogueManager.Instance)
            {
                DialogueManager.Instance.StartDialogue(_data);
            }
            _was_triggered = true;
        }
    }

    void Update()
    {
        if (_pass_dialogue.WasPressedThisFrame())
        {
            DialogueManager.Instance.SkipDialogue(_data);
        }
    }

    
}
