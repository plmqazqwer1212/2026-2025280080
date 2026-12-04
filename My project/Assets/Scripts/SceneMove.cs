using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneMove : MonoBehaviour
{
    public string sceneName;
    public bool resetData;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) { Go(); }
                if (resetData) { GameData.Reset(); }
    }
    public void Go()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
         
    }
}
