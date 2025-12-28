using UnityEngine;

public class PlayerDamagescript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealthScript.instance.lowerhealth();
            CharacterMoveScript.instance.bounceback();
        }
    }
}
