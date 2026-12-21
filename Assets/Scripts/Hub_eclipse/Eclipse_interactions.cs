using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class Eclipse_interactions : MonoBehaviour
{
    public DialogueData _data;

    public TextMeshProUGUI _dialogue_texte;

    public GameObject _bulle_croissant;
    public GameObject _nom_croissant;
    public GameObject _image_fin_eclipse_object;
    public Image _image_fin_eclipse;

    private InputAction _pass_dialogue;


    //variables pour afficher ou non les textes
    private bool _was_triggered = false;


    void Start()
    {
        _image_fin_eclipse_object.SetActive(false);
        _pass_dialogue = InputSystem.actions.FindAction("Attack");
        _nom_croissant.SetActive(false);
        _bulle_croissant.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        //croissant
        _dialogue_texte.font = Resources.Load<TMP_FontAsset>("Fonts/SHPinscher-Regular SDF_unity");
        _bulle_croissant.SetActive(true);
        _nom_croissant.SetActive(true);
        if (other.CompareTag("Player") && _was_triggered == false)
        {
            Debug.Log("heeheehee haaa");
            if (DialogueManager.Instance)
            {
                DialogueManager.Instance.StartDialogue(_data, Color.red);
            }
            _was_triggered = true;
            //_is_passing = true;
        }
    }

    private void Update()
    {
        if (_pass_dialogue.WasPressedThisFrame() && _was_triggered == true )
        {
            _bulle_croissant.SetActive(false);
            _nom_croissant.SetActive(false);
            _dialogue_texte.text = "";
            StartCoroutine(Wait_for_endscreen());

        }
    }
    public IEnumerator Wait_for_endscreen()
    {
        yield return new WaitForSeconds(5);
        _image_fin_eclipse_object.SetActive(true);
        yield return new WaitForSeconds(7);
        float t = 0f;
        while (t<= 2f)
        {
            t += Time.deltaTime;
            _image_fin_eclipse.color = Color.Lerp(Color.white, Color.black, t);
            yield return null;
        }
        
        //Debug.Log();
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("Assets/Scenes/Hub_scene.unity");

    }
}

    
