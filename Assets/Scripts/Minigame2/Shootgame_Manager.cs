using System.Collections;
using TMPro;
using UnityEngine;

public class Shootgame_Manager : MonoBehaviour
{
    private float Timer;
    public TextMeshProUGUI timeText;

    public AudioClip Shoot;
    public bool Shootcheck = false;
    public AudioSource Playersound;
    public AudioClip countdown2;
    public GameObject Curtain2;
    public TextMeshProUGUI Confirm2;
    public bool countdowncheck2;

    public GameObject target;
    public Transform[] targetrange;

    void Start()
    {
        Confirm2.gameObject.SetActive(true);
    }


    private void Update() 
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            InvokeRepeating("SpawnTarget", 0f, 0.4f);
            Confirm2.gameObject.SetActive(false);
            Timer = 45f;
        }

        if (Timer <= 0)
        {
            Timer = 0;
            Curtain2.gameObject.transform.position = Vector3.MoveTowards(Curtain2.gameObject.transform.position, new Vector3(-2f, 3.5f, 0f), 5f * Time.deltaTime);
        }
        else
        {
            Timer -= Time.deltaTime;
            timeText.text = Timer.ToString("0");
            Curtain2.gameObject.transform.position = Vector3.MoveTowards(Curtain2.gameObject.transform.position, new Vector3(-2f, 10.5f, 0f), 5f * Time.deltaTime);
        }


        if (Shootcheck == false && Input.GetKeyDown(KeyCode.Mouse0))
        {
            Playersound.PlayOneShot(Shoot);
            StartCoroutine(Wait());
            Shootcheck = true;
        }


        if (Timer <= 10)
        {
            timeText.color = Color.red;
        }
        else
        {
            timeText.color = Color.white;
        }
        if (Timer <= 3 && countdowncheck2 == false)
        {
            Playersound.PlayOneShot(countdown2, 1.0f);
            countdowncheck2 = true;
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.24f);
        Shootcheck = false;
    }


    void SpawnTarget()
    {
        int randomIndex = Random.Range(0, 2);

        Transform instpoint = targetrange[randomIndex];

        GameObject Newobject = Instantiate(target, instpoint.position, Quaternion.Euler(0, 180, 0));

        Newobject.name = "target";
    }
}
