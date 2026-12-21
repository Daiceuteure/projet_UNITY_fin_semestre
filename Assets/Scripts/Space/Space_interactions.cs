using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class Space_interactions : MonoBehaviour
{
    public Space_game_manager _manager;
    public DialogueData _data;
    private InputAction _pass_dialogue;

    public GameObject _cadre_cidi;
    public GameObject _nom_cidi;
    public GameObject _cadre_croissant;
    public GameObject _nom_croissant;

    public TextMeshProUGUI _dialogue_texte;

    //variables pour afficher ou non les textes
    private bool _was_triggered = false;
    private bool _is_passing = false;
    private int _dialogue_index = 0;


    void Start()
    {
        _pass_dialogue = InputSystem.actions.FindAction("Attack");
        _pass_dialogue.Disable();

        _cadre_cidi.SetActive(false);
        _nom_cidi.SetActive(false);
        _nom_croissant.SetActive(false);
        _cadre_croissant.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        //croissant
        _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/SHPinscher-Regular SDF_unity");
        if (other.CompareTag("Player") && _was_triggered == false)
        {
            _nom_croissant.SetActive(true);
            _cadre_croissant.SetActive(true);
            Debug.Log("heeheehee haaa");
            if (DialogueManager.Instance)
            {
                DialogueManager.Instance.StartDialogue(_data, Color.red);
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
  

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 4)
        {
            //cidy
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/Windows Regular SDF");
            _nom_cidi.SetActive(false);
            _cadre_cidi.SetActive(false);
            _nom_croissant.SetActive(false);
            _cadre_croissant.SetActive(false);
            DialogueManager.Instance.EraseText();
            _manager._eclipse_trigger.SetActive(true);
            _dialogue_index = 5;

        }

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 3)
        {
            //croissant
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/SHPinscher-Regular SDF_unity");
            _nom_cidi.SetActive(false);
            _cadre_cidi.SetActive(false);
            _nom_croissant.SetActive(true);
            _cadre_croissant.SetActive(true);
            DialogueManager.Instance.Dialogue_05(_data, Color.red);
            _dialogue_index = 4;

        }

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 2)
        {
            //cidy
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/Windows Regular SDF");
            _nom_cidi.SetActive(true);
            _cadre_cidi.SetActive(true);
            _nom_croissant.SetActive(false);
            _cadre_croissant.SetActive(false);
            DialogueManager.Instance.Dialogue_04(_data, Color.blue);
            _dialogue_index = 3;
        }

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 1)
        {
            //croissant
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/SHPinscher-Regular SDF_unity");
            _nom_cidi.SetActive(false);
            _cadre_cidi.SetActive(false);
            _nom_croissant.SetActive(true);
            _cadre_croissant.SetActive(true);
            DialogueManager.Instance.Dialogue_03(_data, Color.red);
            _dialogue_index = 2;
        }

        if (_pass_dialogue.WasPressedThisFrame() && _is_passing == false && _dialogue_index == 0)
        {
            //cidy
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/Windows Regular SDF");
            _nom_cidi.SetActive(true);
            _cadre_cidi.SetActive(true);
            _nom_croissant.SetActive(false);
            _cadre_croissant.SetActive(false);
            DialogueManager.Instance.Dialogue_02(_data, Color.blue);
            _dialogue_index = 1;

        }
    }   
}
