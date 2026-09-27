using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;


public class Enemy : MonoBehaviour
{
    Vector2 playerP;
    private TrailRenderer originalTrail;
    LayerMask shootable;
    LayerMask bullsEye;
    AudioSource gunShot;
    ParticleSystem pS;
    private GameObject rotPoint;
    GameObject muzzle;
    Countdown cD;
    DeathScript dS;
    
    Vector2 dir;
    float angle;
    float timeToShoot;
    float timeDelay = .7f;
    Vector2 muzzlePos;
    bool isDrawing = false;

    //bool isDeadeye = false;

    bool canCheat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        cD = GameObject.Find("Game Manager").GetComponent<Countdown>();
        dS = GetComponent<DeathScript>();
    }

    public void SetUpEnemy(TrailRenderer newTrail, LayerMask newMask, AudioSource newGunBang, Vector2 player)
        {
            originalTrail = newTrail;

            shootable = newMask;

            gunShot = newGunBang;

            playerP = player;
        }//SetUpPlayer

    // Update is called once per frame
    void Update()
    {
        if(!cD.notDueling && !isDrawing && dS.isAlive && cD.gameActive)
        {
           StartCoroutine(Draw(playerP));
        }//if

    
    }//update

    void Shoot(Vector2 offset)
    {
        Ray2D ray = new Ray2D(muzzle.transform.position, new Vector2(muzzle.transform.right.x * 100, offset.y));
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, 10000f, shootable);

        if (hit.collider!=null)
        {
        pS.transform.position = hit.point;
        pS.Play();
        TrailRenderer trail = Instantiate(originalTrail, ray.origin, Quaternion.identity);
        StartCoroutine(MoveBulletTrail(trail, hit.point));
        DeathScript deathTrig = hit.collider.GetComponent<DeathScript>();
        StartCoroutine(cD.StartDuel(hit.collider.gameObject, 3));
    
        
        }//if

        else
        {
        TrailRenderer trail = Instantiate(originalTrail, ray.origin, Quaternion.identity); 
        // disambiguate operator by converting offset (Vector2) to Vector3 before addition
        StartCoroutine(MoveBulletTrail(trail, muzzle.transform.right * 100 + ((Vector3)offset)));
        }//else

        gunShot.Play();
        timeToShoot = Time.time + timeDelay;

    }//Shoot

    IEnumerator MoveBulletTrail (TrailRenderer trail, Vector3 hit)
    {
        trail.emitting = true;
        float time = 0;
        Vector3 startPos = trail.transform.position;
        float distance = Vector3.Distance(startPos, hit);
        float remainingDist = distance;
        while(time<1)
        {
            trail.transform.position = Vector3.Lerp(startPos, hit, 1 - (remainingDist/distance));
            time += Time.deltaTime/.1f;
            remainingDist-= Time.deltaTime * 100;
            yield return null; 
        }//while

        trail.transform.position = hit;
        Destroy(trail,.1f);
    }//movebulletrai;

    public IEnumerator Draw(Vector2 target)
    {
        //im pointing towards where the gun is supposed to end up NOT where it currently is which is what i need. the bullseye was a good edition though.
        isDrawing = true;
        Quaternion start = muzzle.transform.rotation;
        muzzlePos = muzzle.transform.position;
        dir = (target - muzzlePos).normalized;
        angle = MathF.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Vector3 angleFormatted = new Vector3(0,0,angle);
        Quaternion end = Quaternion.Euler(angleFormatted);
        rotPoint.transform.rotation = Quaternion.Lerp(start, end,.1f);
        //Debug.DrawRay(muzzlePos, muzzle.transform.right*-1, Color.red, 30f);
        //if its ready to shoot and also checks to see if the gun is pointing at the enemies "target" by casting a ray from the muzzle outward
        if (timeToShoot<Time.time && Physics2D.Raycast(muzzlePos, muzzle.transform.right,100f, bullsEye))
        {
            Shoot(new Vector2(0,0));
            //StartCoroutine("FanFire");
        }//if
       yield return null;
       isDrawing = false;
    }//draw

    IEnumerator FanFire()
    {
        //isDeadeye = true;
        for(int i = 0; i<6; i++)
        {
           yield return new WaitForSeconds(.2f);
           Shoot(GenerateBulletSpread());
        }//for
        //isDeadeye = false;
    }

    Vector2 GenerateBulletSpread()
    {
        float offset;
        offset = Random.Range(-20f,20f);
        return new Vector2(0,offset);
    }


}//enemy script

    

