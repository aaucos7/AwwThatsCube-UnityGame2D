using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerMovement movement;
    public GameManager gameManager;
    // impactThreshold = lực va chạm (tốc độ va chạm).
    public float impactThreshold = 5f;
    // dotThreshold = góc va chạm.
    public float dotThreshold = 0.8f;

    // OnCollisionEnter is a Unity Function.
    // This function runs when we hit another object.
    // We get info about the collision and call it "collisionInfo". 
    void OnCollisionEnter(Collision collisionInfo)
    {
        // Nếu vật thể va chạm không có tag "Obstacle" thì thoát hàm ngay (return)
        // ! = "phủ định" → không phải obstacle.
        if (!collisionInfo.collider.CompareTag("Obstacle")) return;
        float impact = collisionInfo.relativeVelocity.magnitude; // va chạm mạnh hay nhẹ
        float dot = Vector3.Dot(GetComponent<Rigidbody>().velocity.normalized, // 1. hướng player.
                                -collisionInfo.contacts[0].normal); // 2. hướng vào trong vật cản.

        if (impact > impactThreshold && dot > dotThreshold)
        {
            movement.enabled = false;  // Disable the players movement.                                                                   
            FindObjectOfType<GameManager>().EndGame();
        }
    }
}       
        // collision.relativeVelocity = vector vận tốc tương đối giữa player và vật cản.
        // .magnitude = độ dài vector (giống tốc độ).
        // GetComponent = Only gets the components on the same object itself.

        /* Vector3.Dot(A, B)

        A = hướng di chuyển Player.

        B = hướng vào trong bề mặt va chạm.

        Dot product (tích vô hướng) đo độ tương đồng về hướng giữa 2 vector.

        Nếu = 1 → 2 vector trùng hướng. => dot gần 1: Player đang lao thẳng vào chướng ngại vật.

        Nếu = 0 → vuông góc. => dot nhỏ hoặc âm: Player chỉ va chạm nhẹ, trượt ngang qua

        Nếu = -1 → ngược hướng.*/

   
        /* GetComponent<Rigidbody>().velocity.normalized

        GetComponent<Rigidbody>() → lấy Rigidbody gắn trên Player.

        .velocity → vận tốc hiện tại của Player (hướng + độ lớn).

        .normalized → biến vector vận tốc thành vector đơn vị (độ dài = 1, lấy hướng va chạm chứ không phụ thuộc vận tốc nhanh hay chậm.). */

    
        /* -collision.contacts[0].normal

        collision.contacts[0] → lấy điểm va chạm đầu tiên trong danh sách các contact.

        .normal → vector pháp tuyến của mặt va chạm, tức là hướng vuông góc bề mặt chỗ Player đụng vào.
        "-" đảo ngược hướng normal -> để kiểm tra va chạm, ta cần hướng vào trong (ngược lại normal) để so sánh với vận tốc.
        */
