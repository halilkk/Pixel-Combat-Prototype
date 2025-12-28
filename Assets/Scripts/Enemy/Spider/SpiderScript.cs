using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpiderScript : MonoBehaviour
{
    [SerializeField]
    Transform[] positions;

    [SerializeField]
    Slider spiderSlider;

    Transform targetplayer;
    Vector2 playerloc;

    public float spiderspeed;
    public float cooldown;
    public float spiderfastspeed;
    float count;
    bool attackon;

    Animator anim;

    int whichposition;

    public float followrange = 1f;

    BoxCollider2D spidercollider;
    EdgeCollider2D spidercollideredge;

    Rigidbody2D rb;
    public int maxhp;
    public int currenthp;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spidercollider = GetComponent<BoxCollider2D>();
        spidercollideredge = GetComponent<EdgeCollider2D>();
        attackon = true;
        rb = GetComponent<Rigidbody2D>();
        
    }

    private void Start()
    {
        foreach (Transform position in positions)
        {
            position.parent = null; 
        }
        targetplayer =  GameObject.Find("Player").transform;
        currenthp = maxhp;
        spiderSlider.maxValue = maxhp;
        updateSlider();
    }

    private void Update()
    {
        updateSlider();

        if (currenthp <= 0)
        {
            attackon = false;
            currenthp = 0;
            anim.SetTrigger("die");
            spidercollider.enabled = false;
            spidercollideredge.enabled = false;
            Destroy(gameObject, 3f);
            spiderSlider.gameObject.SetActive(false);
        }

        if (!attackon)
            return;

        if (count > 0)
        {
            // �r�mcek durmas� i�in
            count -= Time.deltaTime;
            anim.SetBool("move",false);
        }
        else
        {
            anim.SetBool("move", true);

            if (targetplayer.position.x > positions[0].position.x && targetplayer.position.x < positions[1].position.x)
            {
                playerloc = new Vector2(targetplayer.position.x, transform.position.y);
                transform.position = Vector3.MoveTowards(transform.position,playerloc, spiderfastspeed * Time.deltaTime);

                if (transform.position.x < targetplayer.position.x)
                {
                    transform.localScale = new Vector3((float)0.3, transform.localScale.y, -transform.localScale.z);
                }
                else
                {
                    transform.localScale = new Vector3((float)-0.3, transform.localScale.y, -transform.localScale.z);
                }
            }
            else
            {
                transform.position = Vector3.MoveTowards(transform.position, positions[whichposition].position, spiderspeed * Time.deltaTime);
                if (Vector3.Distance(transform.position, positions[whichposition].position) < 0.1f)
                {
                    count = cooldown;
                    changeposition();
                }

                if (transform.position.x < positions[whichposition].position.x)
                {
                    transform.localScale = new Vector3((float)0.3, transform.localScale.y, -transform.localScale.z);
                }
                else
                {
                    transform.localScale = new Vector3((float)-0.3, transform.localScale.y, -transform.localScale.z);
                }
            }
        }


    }

    void changeposition()
    {
        whichposition++;
        if(whichposition >= positions.Length)
        {
            whichposition = 0;
        }
    }

    // private void OnDrawGizmos()
    //{
      //  Gizmos.color = Color.green;

      //  Gizmos.DrawWireSphere(transform.position,followrange);  
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (spidercollider.IsTouchingLayers(LayerMask.GetMask("PlayerLayer")) && attackon)
        {
            anim.SetTrigger("attack");
            collision.GetComponent<CharacterMoveScript>().bounceback();
            collision.GetComponent<PlayerHealthScript>().lowerhealth();
            attackon = false;
            StartCoroutine(Reattack());
        }
    }
    IEnumerator Reattack()
    {
        yield return new WaitForSeconds(1f);
        attackon = true;
    }
    public IEnumerator BounceBack()
    {
        attackon = false;
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(0f);
        currenthp--;
        updateSlider();

        if(currenthp <= 0)
        {
            attackon = false;
            currenthp = 0;
            anim.SetTrigger("die");
            spidercollider.enabled = false;
            spidercollideredge.enabled = false;
            Destroy(gameObject,3f);
            spiderSlider.gameObject.SetActive(false);  
        }
        else
        {
            for (int i = 0; i < 5; i++)
            {
                rb.linearVelocity = new Vector2(-transform.localScale.x + 1, rb.linearVelocity.y);

                yield return new WaitForSeconds(0.05f);
            }
            anim.SetBool("move",true);

            yield return new WaitForSeconds(0.25f);

            rb.linearVelocity = Vector2.zero;
            attackon = true; 
        }
    }

    void updateSlider()
    {
        spiderSlider.value = currenthp;
    }
}
