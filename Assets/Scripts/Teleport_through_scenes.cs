using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport_through_scenes : MonoBehaviour
{
	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Space"))
		{
			SceneManager.LoadScene("Assets/Scenes/Space_scene.unity");
			//Application.Quit();
			Debug.Log("quitter");
		}
	}
		
  
}
