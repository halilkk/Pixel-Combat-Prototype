using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;


    public int collectedcoin;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        collectedcoin = 0;
    }
}
