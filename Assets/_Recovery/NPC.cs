using UnityEngine;

public class NPC : MonoBehaviour
{
    int health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 100;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public int getHealth()
    {
        return health;
    }
    public void decreaseHealth(int amount)
    {
        setHealth(health - amount);

    }
    public void setHealth(int amount)
    {
        health = amount;
        if (health <= 0)
        {
            destroyNpc();
        }
        
    }
    public void destroyNpc()
    {
        Destroy(gameObject);
    }
    public void hitByOpponent(GameObject g, int amount)
    {
        setHealth(health - amount);
        gameObject.GetComponent<TeamMember>().attack(g);
    }
}

