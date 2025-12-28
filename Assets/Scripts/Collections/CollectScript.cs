using UnityEngine;

public class CollectScript : MonoBehaviour
{
    [SerializeField]
    bool iscoin;
    bool iscollected;

    [SerializeField]
    GameObject coineffect;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && !iscollected)
        {
            iscollected = true;
            GameManager.instance.collectedcoin++;
            UIManager.instance.updatecoin();

            Instantiate(coineffect,transform.position,Quaternion.identity);
            Destroy(gameObject);
        }
    }


}
