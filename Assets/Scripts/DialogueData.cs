using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Data/DialogueData")]
public class DialogueData : ScriptableObject
{
    public string _texte;
    public string _texte02;
    public float _speed;
    public Color _color = Color.white;

}
