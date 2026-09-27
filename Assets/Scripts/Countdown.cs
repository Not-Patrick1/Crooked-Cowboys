using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Numerics;


public class Countdown : MonoBehaviour
{
    public float timeLeft;
    private AudioSource aS;
    public bool notDueling = true;
    public GameObject timer;

    [SerializeField] GameObject restartButton;

    [SerializeField] GameObject player1;
    private PlayerGun player1Script;

    [SerializeField] GameObject player2;
    private Enemy player2Script;

    [SerializeField] Transform player1Spawn;
    [SerializeField] Transform player2Spawn;

    private UnityEngine.Vector2 playerPos;

    [SerializeField] AudioSource gunShot;
    [SerializeField] TrailRenderer gunTracer;
    [SerializeField] LayerMask shootable;
    public bool gameActive = true;
    public bool canCheat;
    int intTime;
    int maxTime;
    int cheatingTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //HOLY FUCK OK I HAVE TO GRAB THE NEW REFERENCE TO THE INSTANTIATED OBJECT. NOT THE ONE IN THE SERIALIZED FIELD. I HAD 2 DIFF SCRIPTS!!!
       GameObject newPlayer = Instantiate(player1, player1Spawn.position, player1.transform.rotation, null);


       GameObject newEnemy = Instantiate(player2, player2Spawn.position, player2.transform.rotation, null);

       player1Script = newPlayer.GetComponent<PlayerGun>();
       player2Script = newEnemy.GetComponent<Enemy>();

       playerPos = newPlayer.transform.position;
       //sets up players and enemys
       player1Script.SetUpPlayer(gunTracer, shootable, gunShot);
       player2Script.SetUpEnemy(gunTracer, shootable, gunShot, playerPos);
    }//awake
    void Start()
    {

      aS = GetComponent<AudioSource>();
      intTime = Convert.ToInt32(timeLeft);
      maxTime = intTime;
      cheatingTime = CreateCheatTime();
      StartCoroutine(StartDuel(null, 3));

    }//start

    // Update is called once per frame
    void Update()
    {
       TrackTime(timeLeft);

        if (!gameActive)
        {
            restartButton.SetActive(true);
        }//if

    }//Update

    public void TrackTime(float time)
    {
        if (notDueling)
        {
            if (time>1)
            {
                
                time-=Time.deltaTime*.6f;
                FormatTime(time); 
                timeLeft = time; 
                if (Math.Floor(time) < intTime)
                {
                    intTime--;
                    aS.Play();
                }//if

            if (canCheat && time<cheatingTime)
                {
                    notDueling = false;
                }//if

            }//if

            else
            {
                notDueling = false;
            }//else

        }//if

    }//TrackTime

    //formats the time by taking the remainder of it being modulated by 60 then taking the floor of that as an int.
    void FormatTime(float timeGiven)
    {
        timeGiven = Mathf.FloorToInt(timeGiven % 60);
        timer.GetComponent<TextMeshProUGUI>().text = "Time: " + timeGiven;
    }//FormatTime


    //simple code for reloading the scene and disabling the restart button
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        restartButton.SetActive(false);
    }//RestartGame


    

    //might not need this anymore, cheating mechanic is interesting but kinda buns.
    int CreateCheatTime()
    {
        return UnityEngine.Random.Range(3, maxTime);
    }//CreateCheatTime



    public IEnumerator StartDuel(GameObject hitPlayer, float time)
    {
        player1Script.ResetMouse();
        
        
        //sets draw to true so that it cant be called right after one player is shot. ? for the null handling stuff. reset the time being tracked.
        notDueling = true;
        hitPlayer?.GetComponent<DeathScript>().Shot();
        Console.WriteLine(hitPlayer.name + " was hit!");
        timeLeft = time;

        //need this for a brief intermission, ill put the code that resets the mouse and does some other bs ui stuff right below
        yield return new WaitForSeconds (1);
    }//StartDuel

}//Countdown
