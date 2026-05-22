using Unity.VisualScripting;
using UnityEngine;

public class FallTrigger : MonoBehaviour
{   
    public Rigidbody brickrb;
    void OnTriggerEnter(Collider other) // Collider other = cái Collider của object vừa va chạm vào trigger đó.
    {
        // Nếu object đi vào có tag "Player".
        // CompareTag chỉ dùng cho GameObject/Collider.
        
            if (other.CompareTag("Player"))
            {
                brickrb.useGravity = true;
            }        
    } 
}
