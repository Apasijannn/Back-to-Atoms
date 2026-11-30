using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFlow : MonoBehaviour
{
    public TextAsset level1Json, trashJson;
    public TableManager table;
    public InteractionResolver interactions;
    public BoxSpawner boxes;
    public HintSystem hints;
    public HUDController hud;
    public ElementCardPopup cardPopup;
    public AudioManager audioManager;
    public GameObject completePanel;
    public TMP_Text completeText;
    LevelDef level;

    void Start()
    {
        Time.timeScale=1;
        level=GameData.LoadLevel(level1Json);
        var trash=GameData.LoadTrashRules(trashJson);
        table.Configure(level);
        var tracker=new ElementTracker(level);
        var reach=new Reachability(level);
        table.ItemSpawned += item => tracker.Observe(item.Definition);
        tracker.Discovered += card => cardPopup.Show(card);
        if (audioManager)
        {
            tracker.Discovered += audioManager.PlayDiscovered;
            interactions.ToolUsed += audioManager.PlayTool;
        }
        tracker.Completed += Finish;
        hud.Configure(level,tracker);
        interactions.Configure(new RecipeBook(level,trash));
        boxes.Configure(level,reach,tracker);
        hints.Configure(level,reach,tracker,interactions);
        boxes.SpawnBox1();
        if (completePanel) completePanel.SetActive(false);
        if (tracker.Found.Count == level.targets.Length) Finish();
    }

    void Finish()
    {
        SaveSystem.Unlock(level.levelId+1);
        completeText.text="Level " + level.levelId + " selesai\n" + string.Join(", ",level.targets);
        completePanel.SetActive(true);
    }

    public void NextLevel() { SceneManager.LoadScene("LevelSelect"); }
    public void MainMenu() { SceneManager.LoadScene("MainMenu"); }
}
