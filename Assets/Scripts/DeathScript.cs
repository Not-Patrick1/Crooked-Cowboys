using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.U2D.IK;

public class DeathScript : MonoBehaviour
{

    public bool isAlive = true;
    private Rigidbody2D rB;

    private int health = 3;
    private DeathDrop dD;

    private Countdown cD;
    void Awake()
    {
        rB = GetComponent<Rigidbody2D>();
        dD = GetComponentInChildren<DeathDrop>();
        cD = GameObject.Find("Game Manager").GetComponent<Countdown>();
    
    }//awake
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        
        if (isAlive && health == 0)
        {
            Death();
        }//if dead
    }//update

    public void Death()
    {
        rB.AddTorque(1800);
        dD.DropGun();
        setLife(false);
        cD.gameActive = false;  
    }//death

    public void Shot()
    {
        health-=1;
    }//shot
    private void setLife(bool status)
    {
       isAlive = status; 
    }//setLife
    
}
