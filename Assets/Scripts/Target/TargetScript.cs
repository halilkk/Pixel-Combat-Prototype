using UnityEngine;

public class TargetScript : MonoBehaviour
{
    Animator anim;
    public int hitcount;

    void Awake()
    {
        anim = GetComponent<Animator>();
        hitcount = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("sword"))
            {  
                hitcount++;
            }
    }

    

    // Update is called once per frame
    void Update()
    {
        if(hitcount == 1)
        {
            anim.SetBool("hit1",true);
        }
        if(hitcount == 2)
        {
            anim.SetBool("hit1", false);
            anim.SetBool("hit2", true);
        }
        if (hitcount == 3)
        {
            anim.SetBool("hit2", false);
            anim.SetBool("hit3", true);
        }
        if (hitcount == 4)
        {
            anim.SetBool("hit3", false);
            hitcount = 0;
        }
    }
}
