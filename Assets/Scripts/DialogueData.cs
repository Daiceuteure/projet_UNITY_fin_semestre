using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Data/DialogueData")]
public class DialogueData : ScriptableObject
{
    public string _texte="";
    public string _texte02="";
    public string _texte03 ="";
    public string _texte04="";
    public string _texte05="";
    public float _speed;
    public Color _color = Color.white;

}
