using UnityEngine;

public class PlayerHealthScript : MonoBehaviour
{
    public static PlayerHealthScript instance;
    public int maxHealth, currentHealth;


    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        currentHealth = maxHealth;
        UIManager.instance.updateslider(currentHealth, maxHealth);
    }

    public void lowerhealth()
    {
        currentHealth--;
        UIManager.instance.updateslider(currentHealth, maxHealth);
        
        if (currentHealth <= 0 )
        {
            currentHealth = 0;
            //gameObject.SetActive( false );
            CharacterMoveScript.instance.playerdied();
        }
    }
}
