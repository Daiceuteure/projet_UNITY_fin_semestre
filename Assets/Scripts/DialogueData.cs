using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Data/DialogueData")]
public class DialogueData : ScriptableObject
{
    public string _texte;
    public float _speed;
    public Color _color = Color.white;

}
