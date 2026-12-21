using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor.VersionControl;
using UnityEngine.TextCore.Text;

public class Hub_bin_interraction : MonoBehaviour
{

    public Camera _player;
    public GameObject _bin_model;
    public DialogueData _data;
    public GameObject _bulle_cidi;
    public GameObject _nom_cidi;
    public GameObject _bulle_bin;
    public GameObject _nom_bin;
    public GameObject _end_image_object;
    public Image _end_image;
    public TextMeshProUGUI _dialogue_texte;


    private InputAction _pass_dialogue;
    private int _dialogue_index = 0;
    private bool _was_triggered = false;

    public static TMP_FontAsset ToTMP(FontAsset source)
    {
        Font font = source.sourceFontFile;
        return TMP_FontAsset.CreateFontAsset(font);
    }

    void Start()
    {
        //_typo_cidi = Resources.Load<FontAsset>("Courier New.ttf")
        _bulle_cidi.SetActive(false);
        _nom_cidi.SetActive(false);
        _bulle_bin.SetActive(false);
        _nom_bin.SetActive(false);
        _end_image_object.SetActive(false);
        _pass_dialogue = InputSystem.actions.FindAction("Attack");
        _pass_dialogue.Disable();
    }
    
    
    void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player") && _was_triggered == false)
        {
            _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/Windows Regular SDF");
            _nom_cidi.SetActive(true);
            _bulle_cidi.SetActive(true);
            Debug.Log("heeheehee haaa");
            if (DialogueManager.Instance)
            {
                DialogueManager.Instance.StartDialogue(_data, Color.blue);
            }
            _was_triggered = true;
            _dialogue_index = 1;
            
        }
    }
    void Update()
    {

        _bin_model.transform.forward = new Vector3(_player.transform.forward.x, 0f, _player.transform.forward.z);

        if (_pass_dialogue.WasPressedThisFrame() && _dialogue_index == 3)
        {
            
            _nom_cidi.SetActive(false);
            _bulle_cidi.SetActive(false);
            _dialogue_texte.text = " ";
            DialogueManager.Instance.EraseText();
            _dialogue_index = 4;
            _pass_dialogue.Disable();
            StartCoroutine(Endscreen());
        }

        if (_pass_dialogue.WasPressedThisFrame() && _dialogue_index == 2)
        {
            //Cidy
            _nom_bin.SetActive(false);
            _bulle_bin.SetActive(false);
            _nom_cidi.SetActive(true);
            _bulle_cidi.SetActive(true);
            DialogueManager.Instance.Dialogue_03(_data, Color.blue);
            _dialogue_index = 3;
        }

        if (_pass_dialogue.WasPressedThisFrame()&& _dialogue_index == 1)
        {
            //bin
            _nom_cidi.SetActive(false);
            _bulle_cidi.SetActive(false);
            _nom_bin.SetActive(true);
            _bulle_bin.SetActive(true);
            DialogueManager.Instance.Dialogue_02(_data, Color.green);
            _dialogue_index = 2;
        }
    }

    public IEnumerator Endscreen()
    {
        yield return new WaitForSeconds(3);
        _end_image_object.SetActive(true);
        yield return new WaitForSeconds(6);
        float t = 0f;
        while (t <= 2f)
        {
            t += Time.deltaTime;
            _end_image.color = Color.Lerp(Color.white, Color.black, t);
            yield return null;
        }
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("Assets/Scenes/Hub_scene.unity");

    }
    
}
