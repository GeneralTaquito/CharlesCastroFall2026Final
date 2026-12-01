using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Manager : MonoBehaviour
{
    public static int HoleScore;
    public static int ShootScore;
    public static int TossScore;


    public TextMeshProUGUI Holescoretext;
    public TextMeshProUGUI Shootscoretext;
    public TextMeshProUGUI Tossscoretext;


    public static int FinalScore = ShootScore + TossScore + HoleScore;
    private void Update()
    {
        Holescoretext.text = HoleScore.ToString("0");
        Shootscoretext.text = ShootScore.ToString("0");
        Tossscoretext.text= TossScore.ToString("0");
        if (Input.GetKey(KeyCode.R)) //add confirmation noti **
        {
            SceneManager.LoadScene("Game");
        }
    }


}
