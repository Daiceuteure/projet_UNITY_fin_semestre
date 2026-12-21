using NUnit.Framework;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI _croissant_texte;

    private InputAction _pass_button;


    public static DialogueManager Instance
    {
        get;private set;
    }

    private void Awake()
    {
        if(DialogueManager.Instance == null)
        {
            DialogueManager.Instance = this;
        }
        else
        {
            gameObject.SetActive(false);
        }

        _pass_button = InputSystem.actions.FindAction("Attack");

    }

    public void StartDialogue(DialogueData _data, Color _color)
    {
        _croissant_texte.color = _color;
        StartCoroutine(TypeLine(_data));
    }

    public void Dialogue_02(DialogueData _data, Color _color)
    {
        _croissant_texte.color = _color;
        StopAllCoroutines();
        _croissant_texte.text = "";
        StartCoroutine(TypeLine02(_data));
    }

    public void Dialogue_03(DialogueData _data, Color _color)
    {
        _croissant_texte.color = _color;
        StopAllCoroutines();
        _croissant_texte.text = "";
        StartCoroutine(TypeLine03(_data));
    }

    public void Dialogue_04(DialogueData _data, Color _color)
    {
        _croissant_texte.color = _color;
        StopAllCoroutines();
        _croissant_texte.text = "";
        StartCoroutine(TypeLine04(_data));
    }

    public void Dialogue_05(DialogueData _data, Color _color)
    {
        _croissant_texte.color = _color;
        StopAllCoroutines();
        _croissant_texte.text = "";
        StartCoroutine(TypeLine05(_data));
    }

    public void EraseText()
    {
        _croissant_texte.text = "";
    }
    public void SkipDialogue(DialogueData _data)
    {
        StopAllCoroutines();
        _croissant_texte.text = _data._texte;
    }

    public IEnumerator TypeLine(DialogueData _data)
    {
        _pass_button.Disable();
        foreach (char c in _data._texte.ToCharArray())
        {
            _croissant_texte.text += c;
            yield return new WaitForSeconds(_data._speed);
        }
        _pass_button.Enable();

    }

    public IEnumerator TypeLine02(DialogueData _data)
    {
        _pass_button.Disable();
        foreach (char c in _data._texte02.ToCharArray())
        {
            _croissant_texte.text += c;
            yield return new WaitForSeconds(_data._speed);
        }
        _pass_button.Enable();
    }


    public IEnumerator TypeLine03(DialogueData _data)
    {
        _pass_button.Disable();
        foreach (char c in _data._texte03.ToCharArray())
        {
            _croissant_texte.text += c;
            yield return new WaitForSeconds(_data._speed);
        }
        yield return new WaitForEndOfFrame();

        _pass_button.Enable();
    }



    public IEnumerator TypeLine04(DialogueData _data)
    {
        _pass_button.Disable();
        foreach (char c in _data._texte04.ToCharArray())
        {
            _croissant_texte.text += c;
            yield return new WaitForSeconds(_data._speed);
        }
        _pass_button.Enable();
    }


    public IEnumerator TypeLine05(DialogueData _data)
    {
        _pass_button.Disable();
        foreach (char c in _data._texte05.ToCharArray())
        {
            _croissant_texte.text += c;
            yield return new WaitForSeconds(_data._speed);
        }
        _pass_button.Enable();
    }
}
