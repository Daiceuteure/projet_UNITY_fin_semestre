using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor.VersionControl;
using UnityEngine.TextCore.Text;

public class Bakery_interractions : MonoBehaviour
{

    public Camera _player;
    public GameObject _euyener_model;
    public DialogueData _data;

    public GameObject _bulle_cidi;
    public GameObject _nom_cidi;
    public GameObject _bulle_euyener;
    public GameObject _nom_euyener;
    public GameObject _image_fin_object;
    public Image _image_fin;
    public TextMeshProUGUI _dialogue_texte;

    private InputAction _pass_dialogue;
    private int _dialogue_index = 0;
    private bool _was_triggered = false;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bulle_cidi.SetActive(false);
        _nom_cidi.SetActive(false);
        _bulle_euyener.SetActive(false);
        _nom_euyener.SetActive(false);
        _image_fin_object.SetActive(false);
        _pass_dialogue = InputSystem.actions.FindAction("Attack");
        _pass_dialogue.Disable();

        Vector3 _euyener_forward = _euyener_model.transform.forward;
    }


    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player") && _was_triggered == false)
        {
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/MonsieurLaDoulaise-Regular SDF");
            _nom_euyener.SetActive(true);
            _bulle_euyener.SetActive(true);
            if (DialogueManager.Instance)
            {
                DialogueManager.Instance.StartDialogue(_data, Color.black);
            }
            _was_triggered = true;
            _dialogue_index = 1;
            
        }
    }

    void Update()
    {
        if (_dialogue_index > 0 && _dialogue_index < 4)
        {
            _euyener_model.transform.forward = new Vector3(_player.transform.forward.x, 0f, _player.transform.forward.z);
        }
        if (_pass_dialogue.WasPressedThisFrame() && _dialogue_index == 3)
        {
            _nom_cidi.SetActive(false);
            _bulle_cidi.SetActive(false);
            _nom_euyener.SetActive(false);
            _bulle_euyener.SetActive(false);
            DialogueManager.Instance.EraseText();
            _dialogue_index = 4;
            _pass_dialogue.Disable();
            StartCoroutine(Endscreen());
        }

        if (_pass_dialogue.WasPressedThisFrame() && _dialogue_index == 2)
        {
            //Euyener
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/MonsieurLaDoulaise-Regular SDF");
            _nom_cidi.SetActive(false);
            _bulle_cidi.SetActive(false);
            _nom_euyener.SetActive(true);
            _bulle_euyener.SetActive(true);
            DialogueManager.Instance.Dialogue_03(_data, Color.black);
            _dialogue_index = 3;
        }

        if (_pass_dialogue.WasPressedThisFrame() && _dialogue_index == 1)
        {
            //cidy
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/Windows Regular SDF");
            _nom_cidi.SetActive(true);
            _bulle_cidi.SetActive(true);
            _nom_euyener.SetActive(false);
            _bulle_euyener.SetActive(false);
            DialogueManager.Instance.Dialogue_02(_data, Color.blue);
            _dialogue_index = 2;
        }
    }
    public IEnumerator Endscreen()
    {
        yield return new WaitForSeconds(3);
        _image_fin_object.SetActive(true);
        yield return new WaitForSeconds(6);
        float t = 0f;
        while (t <= 2f)
        {
            t += Time.deltaTime;
            _image_fin.color = Color.Lerp(Color.white, Color.black, t);
            yield return null;
        }
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("Assets/Scenes/Hub_scene.unity");

    }
}
