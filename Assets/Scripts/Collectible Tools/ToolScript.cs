using UnityEngine;

public class ToolScript : MonoBehaviour
{
    [SerializeField]
    bool isspear, issword;
    private void OnTriggerEnter2D(Collider2D other)
    {


        if (other.CompareTag("Player"))
        {
            if(issword)
            {
                other.GetComponent<CharacterMoveScript>().swordmode();
                //CharacterMoveScript.instance.swordmode();
            }

            if(isspear)
            {
                other.GetComponent<CharacterMoveScript>().spearmode();
            }


            Destroy(gameObject);
        }
    }
}
