using UnityEngine;
using System.Collections;
using TMPro;
public class Space_dialogues : MonoBehaviour
{

    public TextMeshProUGUI _croissant_texte;
    public string[] _lines;
    public float _textSpeed;

    private int _dialogue_index;


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartDialogue()
    {
        _dialogue_index = 0;
        StartCoroutine(TypeLine());
    }

    public IEnumerator TypeLine()
    {
        foreach (char c in _lines[_dialogue_index].ToCharArray())
        {
            _croissant_texte.text += c;
            yield return new WaitForSeconds(_textSpeed);
        }
    }
}
