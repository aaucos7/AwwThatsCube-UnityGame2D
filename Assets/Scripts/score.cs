using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Score : MonoBehaviour
{ 
    public Transform player;
    public TextMeshProUGUI scoreText;
    void Update()
    {   
        // 0 = lấy số nguyên (ex: 0.0 = lấy 1 số thập phân phía sau)
        scoreText.text = player.position.z.ToString("0"); 
    }
}
