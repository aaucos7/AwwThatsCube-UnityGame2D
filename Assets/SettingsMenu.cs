using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    public AudioMixer audioMixer;
    // Reference to the dropdown UI element for resolutions
    // 3. Add each of the resolutions to the dropdown
    // Dropdown is part of UnityEngine.UI
    public TMPro.TMP_Dropdown resolutionDropdown;
    // 2. Array to hold available screen resolutions
    Resolution[] resolutions;
    // Called as soon as the scene loads
    void Start()
    {
        // 1. Screen.resolutions = get all the list of available resolutions
        resolutions = Screen.resolutions;
        // 4. Clear default options in the dropdown (start fresh)
        resolutionDropdown.ClearOptions();
        // 7. Create a list to hold the resolution options
        // Array has a fixed size, but the size of a list can be changed
        List<string> options = new List<string>();
        // Track the current resolution index
        int currentResolutionIndex = 0;
        // 8. Populate the options list with resolution strings
        for (int i = 0; i < resolutions.Length; i++)
        {
            // Dán nhãn đẹp cho từng hộp (vd: 1920 x 1080 thay vì 1920,1080).
            string option = resolutions[i].width + " x " + resolutions[i].height;
            // Add this option to the list
            options.Add(option);
            // resolutions[i] is the current resolution we looking at.
            /* So sánh 2 cái này để xem resolution list có giống với màn hình hiện tại của game k?
               Nếu match thì currentResolutionIndex = i*/
            // Note lại hộp user đang dùng (khi mở menu thì highlight sẵn nó)
            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                // This is the current resolution
                currentResolutionIndex = i;
            }
        }

        // 5. Add the options to the dropdown
        // 6. AddOptions takes a List<string> not an array
        resolutionDropdown.AddOptions(options);
        // Sau cùng, bày hàng ra kệ
        // 9. Set the dropdown's value to the current resolution index
        resolutionDropdown.value = currentResolutionIndex;
        // 10. To ensure the dropdown displays the current resolution
        resolutionDropdown.RefreshShownValue();
    }

    public void SetResolution(int resolutionIndex)
    {
        // Get the selected resolution (from users) from the resolutions array
        // [resolutionIndex] = Hãy lấy cái hộp số mấy trong kệ hàng resolutions.
        // resolutions = Mảng được lấy từ Screen.resolutions.
        /* Ví dụ resolutions[0] = 1920x1080
         * resolutions[1] = 1280x720
         * resolutions[2] = 2560x1440
         * Nếu người dùng chọn cái hộp số 1 trong dropdown thì resolutionIndex = 1
         * Lúc này resolutions[resolutionIndex] = resolutions[1] = 1280x720
         */
         /* Resolution = struct (kiểu dữ liệu cấu trúc) có sẵn trong UnityEngine
                         Nó chứa thông tin về độ phân giải (width x height x refreshRate)
            SetResolution() = Cần lấy ra giá trị cụ thể (vd: width, height) ở trong hộp Resolution
                              Vì Unity không biết bạn muốn lấy cái gì trong struct Resolution.
         */
        Resolution resolution = resolutions[resolutionIndex];
        // Set the screen resolution
        // The third parameter is whether to use fullscreen mode
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    public void SetVolume(float volume)
    {
        // Set the volume in the audio mixer
        // Assuming "volume" is the exposed parameter name in the AudioMixer
        audioMixer.SetFloat("volume", volume);
    }


    public void SetQuality(int qualityIndex)
    {
        // Set the quality level based on the index
        // Quality levels are defined in the Unity project settings
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
}
