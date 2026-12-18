using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class Space_interactions : MonoBehaviour
{
    public DialogueData _data;
    private InputAction _pass_dialogue;

    //variables pour afficher ou non les textes
    private bool _was_triggered = false;
    private bool _is_passing = false;
    private int _dialogue_index = 0;


    void Start()
    {
        _pass_dialogue = InputSystem.actions.FindAction("Interact");
        _pass_dialogue.Disable();
    }

    void OnTriggerEnter(Collider other)
    {
        //Time.timeScale = 0f;
        if (other.CompareTag("Player") && _was_triggered == false)
        {
            Debug.Log("heeheehee haaa");
            if (DialogueManager.Instance)
            {
                DialogueManager.Instance.StartDialogue(_data);
            }
            _was_triggered = true;
            //_is_passing = true;
        }
    }

    void Update()
    {
        /*if (_pass_dialogue.WasPressedThisFrame() && _is_passing == true)
        {
            //DialogueManager.Instance.SkipDialogue(_data);
            //_is_passing = false;
        }
        */

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 0)
        {
            DialogueManager.Instance.Dialogue_02(_data);
            _dialogue_index = 1;
                       
        }

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 1)
        {
            DialogueManager.Instance.Dialogue_03(_data);
            _dialogue_index = 2;
            Debug.Log("dialogue_03");
        }

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 2)
        {
            DialogueManager.Instance.Dialogue_04(_data);
            _dialogue_index = 3;
            Debug.Log("dialogue_04");
        }

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 3)
        {
            DialogueManager.Instance.Dialogue_05(_data);
            _dialogue_index = 4;
        }

    }   
}
