using UnityEngine;

public class ExplodingFloor : MonoBehaviour
{
    public HoleGame_Manager HGmanager;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (other.gameObject.TryGetComponent<Ball_Script>(out Ball_Script ball))
            {
                ball.Explodewrong();
                HGmanager.Ballcount -= 1;
            }
        }
    }
}
