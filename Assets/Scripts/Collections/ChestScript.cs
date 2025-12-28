using UnityEngine;

public class ChestScript : MonoBehaviour
{
    bool open;
    bool collected;
    Animator anim;

    [SerializeField]
    GameObject coineffect;

    Vector3 effectloc;
    
    

    private void Start()
    {
        anim = GetComponent<Animator>();
        effectloc = new Vector2(transform.position.x, transform.position.y+(float)0.1);
    }

    private void FixedUpdate()
    {
        if (anim != null)
        {
            anim.SetBool("open", open);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !collected)
        {
            open = true;
            collected = true;
            Instantiate(coineffect,effectloc,Quaternion.identity);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            open = false;
        }
    }

}
