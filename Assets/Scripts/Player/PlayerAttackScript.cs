using UnityEngine;

public class PlayerAttackScript : MonoBehaviour
{
    [SerializeField]
    Collider2D SwordCollider;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(SwordCollider.IsTouchingLayers(LayerMask.GetMask("EnemyLayer")))
        {
            if(collision.CompareTag("spider"))
            {
                StartCoroutine(collision.GetComponent<SpiderScript>().BounceBack());
            }
        }
    }
}
