using UnityEngine;

public class CharSet : MonoBehaviour
{
    public int maxHealth;
    [SerializeField] private int currHp;
    public int dmg;

    void Start()
    {
        currHp = maxHealth;
    }

    public void TakeDmg(int damage)
    {
        currHp -= damage;

        if (currHp <= 0)
        {
            Destroy(gameObject);
        }
    }
}
