using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI _croissant_texte;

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
    }

    public void StartDialogue(DialogueData _data)
    {
        StartCoroutine(TypeLine(_data));
    }

    public IEnumerator TypeLine(DialogueData _data)
    {
        foreach (char c in _data._texte.ToCharArray())
        {
            _croissant_texte.text += c;
            yield return new WaitForSeconds(_data._speed);
        }
    }
    
}
