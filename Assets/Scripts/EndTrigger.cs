using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public GameManager gameManager;
    // OnCollisionEnter won't work if you're collider is marked as trigger. 
    void OnTriggerEnter()
    {
       gameManager.CompleteLevel();
    }
    
}
