using System;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System.Numerics;
namespace UnityEngine
{
    public class PlayerGun : MonoBehaviour
    {

        TrailRenderer originalTrail;
        LayerMask shootable;
        AudioSource gunShot;
        private ParticleSystem pS;
        private GameObject rotPoint;
        private GameObject muzzle;
        private DeathScript playerStatus;
        private Countdown cD;

        private Vector3 startPos;
        private Mouse mouse;

        
        Vector2 muzzlePos;
        Vector2 dir;
        float timeDelay = .7f;
        float timeToShoot;
        float angle;
        EdgeCollider2D tempRotPoint;
    

        public void SetUpPlayer(TrailRenderer newTrail, LayerMask newMask, AudioSource newGunBang)
        {
            originalTrail = newTrail;

            shootable = newMask;

            gunShot = newGunBang;
        }//SetUpPlayer

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            tempRotPoint = GetComponentInChildren<EdgeCollider2D>(true);
            //same with these motherfuckers, its a child so i should have a better way to do it than this dick cheese.
            rotPoint = tempRotPoint.gameObject;
            //grabs all references needed at start instead of update so i dont blow up my computer. 

        
            // this is fine
            playerStatus = GetComponent<DeathScript>();

            //both of these need to be better, find is a bad system.
            cD = GameObject.Find("Game Manager").GetComponent<Countdown>();
            pS = GameObject.Find("Blood").GetComponent<ParticleSystem>();

            muzzle = GameObject.FindGameObjectWithTag("Muzzle");

            

            mouse = Mouse.current;
            //i wasnt accouting for how the mouse takes only screen coordinates, i had to convert it into screen!
            startPos = Camera.main.WorldToScreenPoint(new Vector3(muzzle.transform.position.x, muzzle.transform.position.y-5, muzzle.transform.position.z));
            ResetMouse();
        
        }//start

        // Update is called once per frame
        void Update()
        {
          

            if (playerStatus.isAlive)
            {   

                //check for the duel being active
                if (cD.notDueling == false)
                {
                    //make cursor visible and call method to move gun
                    Cursor.visible = true;
                    MoveGun();

                    //if left click was pressed and the cooldown is all good shoot the gun.
                    if (Mouse.current.leftButton.wasPressedThisFrame && timeToShoot<Time.time)
                    {
                        gunShot.Play();
                        Shoot();
                        timeToShoot = Time.time + timeDelay;
                    }//if

                }//if the player can draw

                else
                {
                    Cursor.visible = false;
                }//else for the draw timer still hasnt gone off

            }//if the player is alive

        }//update


        void Shoot()
        {
            Ray2D ray = new Ray2D(muzzlePos, dir);
            Debug.DrawRay(ray.origin, ray.direction, Color.red, 10f);
            RaycastHit2D hit =  Physics2D.Raycast(ray.origin, ray.direction, 10000f, shootable);

            if (hit.collider!=null)
             {
        
                pS.transform.position = hit.point;
                pS.transform.eulerAngles = new Vector3(0,0, angle);
                pS.Play();
            
                TrailRenderer trail = Instantiate(originalTrail, ray.origin, Quaternion.identity);
                StartCoroutine(MoveBulletTrail(trail, hit.point, hit.point, hit.collider.gameObject));
                StartCoroutine(cD.StartDuel(hit.collider.gameObject, 3));
             }//if

            else
            {
                TrailRenderer trail = Instantiate(originalTrail, ray.origin, Quaternion.identity); 
                StartCoroutine(MoveBulletTrail(trail, dir *100, dir * 100, null));
            }//else
        }//Shoot

        IEnumerator MoveBulletTrail (TrailRenderer trail, Vector3 hit, Vector3 hit2, GameObject obj)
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
        }//MoveBulletTrail

        void MoveGun()
        {
            muzzlePos = muzzle.transform.position;
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            dir = (mousePos - muzzlePos).normalized;
            angle = MathF.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            rotPoint.transform.eulerAngles = new Vector3(0,0,angle);
        }//MoveGun


        public void ResetMouse()
        {
            mouse.WarpCursorPosition(startPos);
        }//ResetMouse

        public void ActivateGun()
        {
            rotPoint.SetActive(true);
        }//ActivateGun

        public void DisableGun()
        {
            rotPoint.SetActive(false);
        }//DisableGun

    }//PlayerGunScript
}
