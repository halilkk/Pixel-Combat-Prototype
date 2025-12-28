using UnityEngine;

public class groundcheckScript : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D collision)
    {
        CharacterMoveScript playerScript = FindFirstObjectByType<CharacterMoveScript>();
        playerScript.isground = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        CharacterMoveScript playerScript = FindFirstObjectByType<CharacterMoveScript>();
        if (playerScript)
        {
            playerScript.isground = false;
        }
    }
}
