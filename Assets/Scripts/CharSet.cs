using UnityEngine;

public class CharSet : MonoBehaviour
{
    public int maxHp;
    public int currHp;
    public int dmg;

    void Start()
    {
        currHp = maxHp;
    }

    public bool TakeDmg(int damage)
    {
        currHp -= damage;
        Debug.Log(currHp); //testing purposes

        if (currHp <= 0)
        {
            return true;
        }
        return false;
    }
}
