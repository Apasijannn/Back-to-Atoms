using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectController : MonoBehaviour
{
    public Button[] levelButtons;
    public TMP_Text[] levelLabels;
    static readonly string[] Names={"Dapur pagi","Sore","Gudang","Malam"};
    void Start()
    {
        for (int i=0;i<4;i++)
        {
            bool open=i+1<=SaveSystem.UnlockedLevel;
            levelButtons[i].interactable=open && i==0;
            levelLabels[i].text="Level " + (i+1) + "\n" + Names[i] + (open ? "" : "\nTerkunci");
        }
    }
    public void PlayLevel1() { SceneManager.LoadScene("Gameplay"); }
    public void MainMenu() { SceneManager.LoadScene("MainMenu"); }
}
