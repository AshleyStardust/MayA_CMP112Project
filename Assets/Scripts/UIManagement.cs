using UnityEngine;
using UnityEngine.SceneManagement;

//Simple script to restart game once "Play again" button is clicked
//Function is called from the restart button's OnClick() in the inspector
public class UIManagement : MonoBehaviour
{
    public void restart()
    {
        Time.timeScale = 1f;
        Scene thisScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(thisScene.name);
    }
}
