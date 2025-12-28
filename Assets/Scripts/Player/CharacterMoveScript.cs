using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class CharacterMoveScript : MonoBehaviour
{
    public static CharacterMoveScript instance;

    Rigidbody2D rb;

    [SerializeField]
    GameObject player, swordplayer, spearplayer;

    [SerializeField]
    Transform ZeminKontrol;
    public LayerMask ZeminMaske;

    [SerializeField]
    Animator anim,swordanim,spearanim;

    [SerializeField]
    float bouncebacktime, bouncebackpower;
    float bouncecount;

    [SerializeField]
    SpriteRenderer spriterd,swordspriterd, spearspriterd;

    [SerializeField]
    GameObject swordcollider;

    [SerializeField]
    GameObject throwingspear;
    [SerializeField]
    Transform spearthrowlocation;
    

   
    public float movespeed;
    public float jumppower;
    public bool isground;
    bool secondjump;
    bool isleftdirection;
    bool isdead;
    bool swordswing;



    void swordclose()
    {
        swordcollider.SetActive(true);
    }

    private void Start()
    {
        instance = this;
        rb = GetComponent<Rigidbody2D>();
        isdead = false;
        swordcollider.SetActive(false);
    }

    
    private void Update()
    {
        if (isdead)
        {
            return;
        }
        if (bouncecount <= 0)
        {
        move();
        jump();
        changedirection();

            AnimatorStateInfo stateInfo = swordanim.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName("swordswing"))
            {
                if (isground)
                {
                    rb.linearVelocity = Vector2.zero;                    
                }
            }



            if (player.activeSelf)
            {
                spriterd.color = new Color(spriterd.color.r, spriterd.color.g, spriterd.color.b, 1f);
            }

            if (swordplayer.activeSelf)
            {
                swordspriterd.color = new Color(swordspriterd.color.r, swordspriterd.color.g, swordspriterd.color.b, 1f); ;
            }

            if (spearplayer.activeSelf)
            {
                spearspriterd.color = new Color(spearspriterd.color.r, spearspriterd.color.g, spearspriterd.color.b, 1f); ;
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                
                if (swordspriterd.enabled)
                {
                    swordanim.SetTrigger("swordswing");
                    Invoke("swordclose", 0.5f);
                }
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                if(spearspriterd.enabled)
                {
                    spearanim.SetTrigger("attack");
                }
           
            }

            if (Input.GetKeyDown(KeyCode.R) && spearspriterd.enabled)
            {
                spearanim.SetTrigger("throw");
                Invoke("throwspear", .2f);
            }


        }
        else
        {
            bouncecount -= Time.deltaTime;
            if(isleftdirection)
            {
                rb.linearVelocity = new Vector2(bouncebackpower, (float)0.3);
            }
            else
            {
                rb.linearVelocity = new Vector2(-bouncebackpower, (float)0.3);
            }
        }
        
        if (player.activeSelf)
        {
        anim.SetBool("isground",isground);
        anim.SetFloat("movespeed", Mathf.Abs(rb.linearVelocity.x));
        }
        
        if (swordplayer.activeSelf)
        {
            swordanim.SetFloat("movespeed", Mathf.Abs(rb.linearVelocity.x));
            swordanim.SetBool("isground", isground);
        }

        if (spearplayer.activeSelf)
        {
            spearanim.SetBool("isground", isground);
            spearanim.SetFloat("movespeed", Mathf.Abs(rb.linearVelocity.x));
        }

    }

    void throwspear()
    {
        GameObject spear = Instantiate(throwingspear, spearthrowlocation.position, spearthrowlocation.rotation);
        spear.transform.localScale = transform.localScale;
        spear.GetComponent<Rigidbody2D>().linearVelocity = spearthrowlocation.right * transform.localScale.x * 3f;
    }

    void changedirection()
    {
        if (rb.linearVelocity.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            isleftdirection = true;
        }
        else if (rb.linearVelocity.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            isleftdirection = false;
        }
    }

    void move()
    {
        float h = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(h *  movespeed, rb.linearVelocity.y  );
    }

    void jump()
    {   
       
        //isground = Physics2D.OverlapCircle(ZeminKontrol.position, .2f,ZeminMaske);

        if(Input.GetButtonDown("Jump") && (isground || secondjump))
        {
            if(isground)
            {
                secondjump = true;
            }
            else
            {
                secondjump= false;
            }

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumppower);
            
        }
       
    }

    public void bounceback()
    {
        bouncecount = bouncebacktime;
        rb.linearVelocity = new Vector2(0,rb.linearVelocity.y);
        spriterd.color = new Color(spriterd.color.r, spriterd.color.g, spriterd.color.b, 0.5f);

        if(swordplayer.activeSelf)
        {
            swordspriterd.color = new Color(swordspriterd.color.r, swordspriterd.color.g, swordspriterd.color.b, 0.5f);
        }

        if(spearplayer.activeSelf)
        {
            spearspriterd.color = new Color(spearspriterd.color.r, spearspriterd.color.g, spearspriterd.color.b, 0.5f);
        }
    }
        
    public void playerdied()
    {
        rb.linearVelocity = Vector2.zero;
        isdead = true;
        
        if (player.activeSelf)
        {
            anim.SetTrigger("isdead");
        }

        if (swordplayer.activeSelf)
        {
            swordanim.SetTrigger("isdead");
        }

        if (spearplayer.activeSelf)
        {
            spearanim.SetTrigger("isdead");
        }

        StartCoroutine(restartscene());
    }

    IEnumerator restartscene()
    {
        yield return new WaitForSeconds(2f);

        GetComponent<SpriteRenderer>().enabled = false;
        //Destroy(gameObject);  bunu yaparsak playeri yok ettiği için tekrardan yaratamıyor, sadece spriteni disable hale getiriyoruz

        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void swordmode()
    {
        spriterd.enabled = false;
        spearspriterd.enabled = false;
        swordspriterd.enabled = true;
        // Çalışıyor ama kılıcı alırken takılmadan daha smooth olsa iyi olur
    }

    public void spearmode()
    {
        spriterd.enabled = false;
        swordspriterd.enabled = false;
        spearspriterd.enabled = true;
    }

    
}
