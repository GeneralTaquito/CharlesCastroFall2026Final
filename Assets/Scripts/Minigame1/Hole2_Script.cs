using UnityEngine;

public class Hole2_Script : MonoBehaviour
{
    public Transform[] Spots;
    private int index;
    public HoleGame_Manager HGmanager;

    public void Start()
    {
        transform.position = Spots[3].transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Game_Manager.HoleScore += 250;
            if (other.gameObject.TryGetComponent<Ball_Script>(out Ball_Script ball))
            {
                ball.Explode();
                HGmanager.Ballcount -= 1;
            }
        }
    }
    public void Update() //its gonna look crazy but this will somehow make each stage have its individual pathing of the scoring hole
    {
        switch (HGmanager.CurrentStage)
        {
            case HoleGame_Manager.Stages.Stage1: // Stage 1 movement (Side to side)
                if (index < 5)
                {
                    transform.position = Vector3.MoveTowards(transform.position, Spots[5].transform.position, 5f * Time.deltaTime);
                    if (transform.position == Spots[5].transform.position)
                    {
                        index = 5;
                    }
                }
                else if (index > 3)
                {
                    transform.position = Vector3.MoveTowards(transform.position, Spots[3].transform.position, 5f * Time.deltaTime);
                    if (transform.position == Spots[3].transform.position)
                    {
                        index = 3;
                    }
                }
                break;
            case HoleGame_Manager.Stages.Stage2: // Stage 2 movement (Up and down)
                if (index < 5)
                {
                    transform.position = Vector3.MoveTowards(transform.position, Spots[5].transform.position, 5f * Time.deltaTime);
                    if (transform.position == Spots[5].transform.position)
                    {
                        index = 5;
                    }
                }
                else if (index > 2)
                {
                    transform.position = Vector3.MoveTowards(transform.position, Spots[2].transform.position, 5f * Time.deltaTime);
                    if (transform.position == Spots[2].transform.position)
                    {
                        index = 2;
                    }
                }
                break;
            case HoleGame_Manager.Stages.Stage3: // Stage 3 movement (Diagonally)
                if (index < 7)
                {
                    transform.position = Vector3.MoveTowards(transform.position, Spots[7].transform.position, 5f * Time.deltaTime);
                    if (transform.position == Spots[7].transform.position)
                    {
                        index = 7;
                    }
                }
                else if (index > 5)
                {
                    transform.position = Vector3.MoveTowards(transform.position, Spots[5].transform.position, 5f * Time.deltaTime);
                    if (transform.position == Spots[5].transform.position)
                    {
                        index = 5;
                    }
                }
                break;
        }
    }
}
