using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string sceneName = "SampleScene"; // Nom exact ☝️

    public void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
       
    }
}