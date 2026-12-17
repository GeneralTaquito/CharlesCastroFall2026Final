using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Manager : MonoBehaviour
{
    public static int HoleScore;
    public static int ShootScore;


    public TextMeshProUGUI Holescoretext;
    public TextMeshProUGUI Shootscoretext;
    public TextMeshProUGUI finalscoretext;


    public static int FinalScore => ShootScore + HoleScore;
    public void Update()
    {
        Holescoretext.text = HoleScore.ToString("0");
        Shootscoretext.text = ShootScore.ToString("0");
        finalscoretext.text = FinalScore.ToString("0");
        if (Input.GetKey(KeyCode.R)) 
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }


}
