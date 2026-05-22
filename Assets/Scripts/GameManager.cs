using UnityEngine;
// SceneManagement = Changing to a different scene or Reload the scene
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    bool gameHasEnded = false;
    public float restartDelay = 1f;
    public GameObject completeLevelUI;
    public void CompleteLevel()
    {   
        completeLevelUI.SetActive(true);
    }
    public void EndGame ()
    {
        // This check makes sure "Game Over" only runs once.
        // 1st collision: gameHasEnded == false → runs block → sets gameHasEnded = true → prints "Game Over".
        // Next collisions: gameHasEnded == true → condition fails → block won’t run again.

        if (gameHasEnded == false)
        {
            gameHasEnded = true;
            Debug.Log("GAME OVER");
            Invoke("Restart", restartDelay);
            // Invoke("MethodName", time) = Gọi 1 hàm khác sau 1 khoảng time nhất định.
            // GAME OVER là báo hiệu cho việc game đã kết thúc khi sau khi switch sang true.
        }
    }

    // Restart - local function (a function declared inside another function) needs to be called before using.
    // unlike EndGame is a Class Method.
    public void Restart()
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // SceneManager.GetActiveScene().name = Returns the name of current scene.
        // SceneManager.LoadScene = Loads the scene with a given name or index (ex:"Level01").
        // -> We can load multiple scenes not only one scene.
    }

    
}
  

