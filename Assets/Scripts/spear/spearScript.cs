using UnityEngine;

public class spearScript : MonoBehaviour
{



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("spider"))
        {
            collision.GetComponent<SpiderScript>().currenthp = 0;
        }
    
    }
}


