using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleport_through_scenes : MonoBehaviour
{
	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Space"))
		{
			SceneManager.LoadScene("Assets/Scenes/Space_scene.unity");
			//Application.Quit;
		}

        if (other.CompareTag("goto_eclipse_hub"))
        {
            SceneManager.LoadScene("Assets/Scenes/Eclipse_scene.unity");
        }

		if (other.CompareTag("goto_bakery"))
		{
			SceneManager.LoadScene("Assets/Scenes/Cake_scene.unity");
		}
    }
		
  
}
