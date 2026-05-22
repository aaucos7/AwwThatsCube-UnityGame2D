using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static string lastSceneName;

    public void LoadSettings()
    {
        SceneManager.LoadScene("SettingsMenu");
    }

    // Gọi hàm này cho nút Back
    public void BackToLastScene()
    {
        // Check xem biến lastSceneName có giá trị hay không.
        // string.IsNullOrEmpty = check xem lastSceneName có phải chuỗi trống hoặc null (chưa gán gì)
        // ! = nếu KHÔNG trống -> có giá trị tên scene rồi.
        if (!string.IsNullOrEmpty(lastSceneName))
        {
            SceneManager.LoadScene(lastSceneName);
        }
        else
        {   
            // Dùng để in warning (màu vàng trong Console)
            Debug.LogWarning("No last scene saved!");
        }
    
    }
}
