using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    public GameObject pauseMenuUI;

    // instance giữ reference đến object PauseMenu đang tồn tại.
    private static PauseMenu instance;

    // Awake() = chạy ngay khi object được tạo trong scene (trước cả khi object được bật hoạt động)
    void Awake()
    {
        // Nếu chưa có PauseMenu nào tồn tại trong game
        if (instance == null)
        {
            // Gán instance bằng object hiện tại
            // Nghĩa là: "Ok, Object này sẽ là PauseMenu chính"
            instance = this;
            // giữ object lại khi load scene mới
            // PauseMenu sẽ tồn tại xuyên suốt toàn bộ game.
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Để tránh PauseMenu spawn new after every new scene, ta xoá cái mới đi.
            Destroy(gameObject);
        }
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))

            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }


    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }


    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}