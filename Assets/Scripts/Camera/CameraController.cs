using UnityEngine;

public class CameraController : MonoBehaviour
{
    CharacterMoveScript player;
    [SerializeField]
    Collider2D boundsbox;

    [SerializeField]
    Transform background;
    Vector2 lastposition;



    void Start()
    {
        player = Object.FindFirstObjectByType<CharacterMoveScript>();

    }
     
    void FixedUpdate()
    {   
        Backgroundmove();

        if (player != null)
        {
            transform.position = new Vector3(
                Mathf.Clamp(player.transform.position.x,boundsbox.bounds.min.x,boundsbox.bounds.max.x), 
                Mathf.Clamp(player.transform.position.y+(float)0.2,boundsbox.bounds.min.y,boundsbox.bounds.max.y), 
                transform.position.z);
        }

        
    }

    void Backgroundmove()
    {
        Vector2 move = new Vector2(transform.position.x - lastposition.x, transform.position.y - lastposition.y);
        background.position += new Vector3(move.x, move.y, 0f);
        lastposition = transform.position;
    }
}
