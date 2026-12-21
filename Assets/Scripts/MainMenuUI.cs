using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public string track1Scene = "Track1_StarlightCircuit";
    public string track2Scene = "Track2_AuroraRush";

    private enum MenuScreen { Main, Tracks, HowToPlay }
    private MenuScreen screen = MenuScreen.Main;

    void Start()
    {
        Time.timeScale = 1f;
    }

    void OnGUI()
    {
        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 40;
        title.alignment = TextAnchor.MiddleCenter;
        title.fontStyle = FontStyle.Bold;
        title.normal.textColor = Color.white;

        GUIStyle sub = new GUIStyle(GUI.skin.label);
        sub.fontSize = 18;
        sub.alignment = TextAnchor.MiddleCenter;
        sub.normal.textColor = new Color(0.9f, 0.9f, 0.9f);

        GUIStyle body = new GUIStyle(GUI.skin.label);
        body.fontSize = 16;
        body.normal.textColor = Color.white;
        body.wordWrap = true;

        if (screen == MenuScreen.Main)
        {
            GUI.Box(new Rect(cx - 260, cy - 220, 520, 440), "");
            GUI.Label(new Rect(cx - 250, cy - 200, 500, 60), "SKY RACERS", title);
            GUI.Label(new Rect(cx - 250, cy - 145, 500, 30), "A 2-Player Split-Screen Racing Game", sub);

            if (GUI.Button(new Rect(cx - 120, cy - 70, 240, 45), "Play / Track Select")) screen = MenuScreen.Tracks;
            if (GUI.Button(new Rect(cx - 120, cy - 10, 240, 45), "How to Play / Controls")) screen = MenuScreen.HowToPlay;
            if (GUI.Button(new Rect(cx - 120, cy + 50, 240, 45), "Quit")) QuitGame();

            GUI.Label(new Rect(cx - 250, cy + 130, 500, 60),
                "CS (General) Sec 1 - Project 2\nTrack 1: World 4 - Level 2 (4-2) | Track 2: World 7 - Level 2 (7-2)", sub);
        }
        else if (screen == MenuScreen.Tracks)
        {
            GUI.Box(new Rect(cx - 320, cy - 200, 640, 400), "");
            GUI.Label(new Rect(cx - 300, cy - 180, 600, 50), "Select Track", title);

            GUI.Label(new Rect(cx - 280, cy - 110, 560, 40), "Track 1: Starlight Circuit (SkyRoads World 4 - Level 2 / The Guiding Star)", body);
            if (GUI.Button(new Rect(cx - 120, cy - 70, 240, 40), "Start Track 1")) SceneManager.LoadScene(track1Scene);

            GUI.Label(new Rect(cx - 280, cy - 10, 560, 40), "Track 2: Aurora Rush (SkyRoads World 7 - Level 2 / Northern Lights)", body);
            if (GUI.Button(new Rect(cx - 120, cy + 30, 240, 40), "Start Track 2")) SceneManager.LoadScene(track2Scene);

            if (GUI.Button(new Rect(cx - 80, cy + 110, 160, 35), "Back")) screen = MenuScreen.Main;
        }
        else if (screen == MenuScreen.HowToPlay)
        {
            GUI.Box(new Rect(cx - 430, cy - 280, 860, 560), "");
            GUI.Label(new Rect(cx - 400, cy - 265, 800, 50), "How to Play / Controls", title);

            string text =
                "GOAL\n" +
                "Race against your friend on SkyRoads-inspired tracks. Complete 3 laps first to win.\n" +
                "If you fall off the track, you will respawn at the last checkpoint.\n\n" +
                "PLAYER 1 CONTROLS\n" +
                "W = Accelerate    S = Brake / Reverse    A = Steer Left    D = Steer Right\n\n" +
                "PLAYER 2 CONTROLS\n" +
                "Up Arrow = Accelerate    Down Arrow = Brake / Reverse    Left Arrow = Steer Left    Right Arrow = Steer Right\n\n" +
                "POWER-UPS (pick up by driving into them)\n" +
                "Nitro (Green): Temporary speed boost + flame effect.\n" +
                "Shield (Blue): Protects you from one slow-down hazard.\n" +
                "Boost Pad: Gives a quick speed burst when you drive over it.\n" +
                "Jump Pad: Launches your car over gaps.\n" +
                "Slow Hazard (Red): Slows your car down unless you have a shield.\n\n" +
                "OTHER\n" +
                "Esc = Pause / Resume    Split-screen: Player 2 is top, Player 1 is bottom.";

            GUI.Label(new Rect(cx - 390, cy - 205, 780, 390), text, body);
            if (GUI.Button(new Rect(cx - 100, cy + 200, 200, 45), "Back to Main Menu")) screen = MenuScreen.Main;
            GUI.Label(new Rect(cx - 200, cy + 250, 400, 25), "(You can also press Esc to go back)", sub);
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape) screen = MenuScreen.Main;
        }
    }

    void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
