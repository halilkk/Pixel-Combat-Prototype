using UnityEngine;

public class CloseSwordCollider : MonoBehaviour
{
    [SerializeField]
    GameObject swordcollider;

    public void CloseSword()
    {
        swordcollider.SetActive(false);
    }
}
