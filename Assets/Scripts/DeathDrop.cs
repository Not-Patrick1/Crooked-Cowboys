using UnityEngine;

public class DeathDrop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created=
    GameObject rotPoint;
    

    public void Awake()
    {
        rotPoint = this.gameObject;
    }
    public void DropGun()
    {
        rotPoint.transform.SetParent(null);
        rotPoint.GetComponent<Rigidbody2D>().gravityScale = 1;
    }//dropgun
}
