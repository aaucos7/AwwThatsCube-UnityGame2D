using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    // Transform of Player (object)
    public Transform player;
    public Vector3 offset;
    // Update is called once per frame
    void Update()
    {
        /*  transform without "T" is reffered to the transformation of the object that
        the script is sitting on (main camera this case). Position is the position of the camera */
        /* transform.position = player.position; 
        -> main camera snaps to be inside the player object (firstperson view) */
        // Offset will add all their transform numbers onto player transform numbers

        transform.position = player.position + offset;

    }
}
