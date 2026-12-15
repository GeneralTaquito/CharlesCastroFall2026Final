using System;
using System.Collections;
using System.Threading;
using TMPro;
using UnityEngine;

public class HoleGame_Manager : MonoBehaviour
{
    private float Timer = 30;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI Confirm;
    public GameObject Curtain;
    public GameObject Ball;
    public Transform Spawnpos;

    public AudioClip Countdown;
    public AudioClip curtainsound;
    public bool countdowncheck = false;
    public AudioSource Playersounds;

    public int Ballcount;
    private int Maxedcount = 9;

    public Stages CurrentStage = Stages.None;
    public enum Stages
    {
        None = 0,
        Stage1 = 1,
        Stage2 = 2,
        Stage3 = 3,
    }

    private void Start()
    {
        Confirm.gameObject.SetActive(true);
        Curtain.gameObject.transform.position = new Vector3(-2f, 3.5f, 0f);
        timeText.gameObject.SetActive(false);
    }
    IEnumerator Spawnball()
    {
        while (Ballcount < Maxedcount)
        {
            Instantiate(Ball, Spawnpos);
            Ballcount++;
            yield return new WaitForSeconds(1f);
        }
    }

    public void Update()
    {
        if (Ballcount < 1)
        {
            StartCoroutine(Spawnball());
        }
        switch (CurrentStage)
        {
            case Stages.None:
                if (Input.GetKeyDown(KeyCode.E))
                {
                    StartCoroutine(CommenceStage());
                    Confirm.gameObject.SetActive(false);
                }
                break;

            case Stages.Stage1: //stage 1 prep
                Debug.Log("Stage 1 Starts");
                if (Timer <= 0) 
                {
                    Timer = 0;
                    Curtain.gameObject.transform.position = Vector3.MoveTowards(Curtain.gameObject.transform.position, new Vector3(-2f, 3.5f, 0f), 5f * Time.deltaTime);
                    StartCoroutine(Stage2Trans());
                }
                else
                {
                    Timer -= Time.deltaTime;
                    timeText.text = Timer.ToString("0");
                    Curtain.gameObject.transform.position = Vector3.MoveTowards(Curtain.gameObject.transform.position, new Vector3(-2f, 10.5f, 0f), 5f * Time.deltaTime);
                }
                    break;

            case Stages.Stage2: //stage 2 prep
                Debug.Log("Stage 2 Starts");
                if (Timer <= 0)
                {
                    Timer = 0;
                    Curtain.gameObject.transform.position = Vector3.MoveTowards(Curtain.gameObject.transform.position, new Vector3(-2f, 3.5f, 0f), 5f * Time.deltaTime);
                    StartCoroutine(Stage3Trans());
                }
                else
                {
                    Timer -= Time.deltaTime;
                    timeText.text = Timer.ToString("0");
                    Curtain.gameObject.transform.position = Vector3.MoveTowards(Curtain.gameObject.transform.position, new Vector3(-2f, 10.5f, 0f), 5f * Time.deltaTime);
                }
                break;

            case Stages.Stage3: //stage 3 prep
                Debug.Log("Stage 3 Starts");
                if (Timer <= 0)
                {
                    Timer = 0;
                    Curtain.gameObject.transform.position = Vector3.MoveTowards(Curtain.gameObject.transform.position, new Vector3(-2f, 3.5f, 0f), 5f * Time.deltaTime);
                    StartCoroutine(MinigameEnd());
                }
                else
                {
                    Timer -= Time.deltaTime;
                    timeText.text = Timer.ToString("0");
                    Curtain.gameObject.transform.position = Vector3.MoveTowards(Curtain.gameObject.transform.position, new Vector3(-2f, 10.5f, 0f), 5f * Time.deltaTime);
                }
                break; // -> into next game
        }
        if (Timer <= 10)
        {
            timeText.color = Color.red;
        }
        else
        {
            timeText.color = Color.white;
        }
        if (Timer <= 3 && countdowncheck == false)
        {
            Playersounds.PlayOneShot(Countdown, 1.0f);
            countdowncheck = true;
        }
    }

    IEnumerator CommenceStage()
    {
        yield return new WaitForSeconds(3f);
        Timer = 30f;
        CurrentStage = Stages.Stage1;
        timeText.gameObject.SetActive(true);
        Playersounds.PlayOneShot(curtainsound, 1.0f);
    }

    IEnumerator Stage2Trans()
    {
        yield return new WaitForSeconds(3f);
        Timer = 30f;
        CurrentStage = Stages.Stage2;
        countdowncheck = false;
    }
    IEnumerator Stage3Trans()
    {
        yield return new WaitForSeconds(3f);
        Timer = 30f;
        CurrentStage = Stages.Stage3;
        countdowncheck = false;
    }


    IEnumerator MinigameEnd()
    {
        yield return new WaitForSeconds(3f);
        // reveal score and fade to the next minigame also chalk down the score to add to the final score total
    }
}
