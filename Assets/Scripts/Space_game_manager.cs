using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Space_game_manager : MonoBehaviour
{
    public GameObject _eclipse_trigger;
    public Camera _player;
    public GameObject _croissant;
    public TextMeshProUGUI _real_time;

    void Start()
    {
        
        _eclipse_trigger.SetActive(false); 
    }
    void Update()
    {
        _croissant.transform.forward = new Vector3 (_player.transform.forward.x, 0f, _player.transform.forward.z);
        //_real_time.text = System.DateTime.Now.ToString();
    }
}
