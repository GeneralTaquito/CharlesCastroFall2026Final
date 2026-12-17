using Unity.VisualScripting;
using UnityEngine;

public class Target : MonoBehaviour
{
    public Game_Manager gamemanager;
    public Shootgame_Manager shootmanager;
    public AudioClip ding;
    public AudioSource stuff;
    void OnMouseDown()
    {
        Debug.Log("happens");
        Invoke(nameof(Shot), 0.2f); //invoke is cool
    }

    void Shot()
    {
        stuff.PlayOneShot(ding);
        Destroy(gameObject);
        Game_Manager.ShootScore += 100;
    }

    public void Update() 
    {
        if (transform.position.z > shootmanager.targetrange[2].position.z && transform.position.y == shootmanager.targetrange[0].position.y)
        {
            transform.position = Vector3.MoveTowards(transform.position, shootmanager.targetrange[2].position, 5f * Time.deltaTime);
        }
        else if (transform.position.z < shootmanager.targetrange[3].position.z && transform.position.y == shootmanager.targetrange[1].position.y)
        {
            transform.position = Vector3.MoveTowards(transform.position, shootmanager.targetrange[3].position, 5f * Time.deltaTime);
        }
    }
}
