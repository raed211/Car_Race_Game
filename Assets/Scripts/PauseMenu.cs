using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public RaceManager raceManager;
    public string mainMenuSceneName = "MainMenu";
    public bool paused = false;

    void Update()
    {
        // RaceManager calls TogglePause on Escape
    }

    public void TogglePause()
    {
        if (paused) Resume(); else Pause();
    }

    public void Pause()
    {
        paused = true;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    void OnGUI()
    {
        if (!paused) return;

        GUI.Box(new Rect(Screen.width / 2 - 160, Screen.height / 2 - 140, 320, 280), "Paused");
        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.alignment = TextAnchor.MiddleCenter;
        s.fontSize = 18;
        s.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height / 2 - 100, 300, 30), "Race paused", s);

        if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 200, 40), "Resume")) Resume();
        if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2, 200, 40), "Restart")) Restart();
        if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 + 50, 200, 40), "Main Menu")) MainMenu();
    }
}
