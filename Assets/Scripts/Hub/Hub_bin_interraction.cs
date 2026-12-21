using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Hub_bin_interraction : MonoBehaviour
{
    /*
    public DialogueData _data;
    public GameObject _bulle_cidi;
    public GameObject _nom_cidi;
    public TextMeshProUGUI _dialogue_texte;

    private InputAction _pass_dialogue;
    private int _dialogue_index = 0;
    private bool _was_triggered = false;
    void Start()
    {
        _pass_dialogue.Disable();
        _bulle_cidi.SetActive(false);
        _nom_cidi.SetActive(false);
        _pass_dialogue = InputSystem.actions.FindAction("Attack");
    }

    void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player") && _was_triggered == false)
        {
            _bulle_cidi.SetActive(true);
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
        if (_pass_dialogue.WasPressedThisFrame()&& _dialogue_index == 0)
        {
            //cidy
            _nom_cidi.SetActive(true);
            _bulle_cidi.SetActive(true);
            DialogueManager.Instance.Dialogue_02(_data);
        }
    }
    */
}
