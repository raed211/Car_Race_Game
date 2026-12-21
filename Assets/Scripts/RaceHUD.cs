using UnityEngine;

public class RaceHUD : MonoBehaviour
{
    public RaceManager raceManager;
    public CarRaceProgress player1;
    public CarRaceProgress player2;

    public string countdownText = "";
    public string messageText = "";
    public float messageTimer = 0f;
    public bool showWinner = false;
    public string winnerText = "";



    public void ShowCountdown(string text) { countdownText = text; }
    public void HideCountdown() { countdownText = ""; }

    public void ShowLapMessage(string playerName, int lap, int total)
    {
        messageText = playerName + " - Lap " + lap + "/" + total;
        messageTimer = 1.8f;
    }

    public void ShowMessage(string msg)
    {
        messageText = msg;
        messageTimer = 4f;
    }

    public void ShowWinner(string winnerName, float time)
    {
        showWinner = true;
        winnerText = winnerName + " Wins!\nTime: " + FormatTime(time);
        messageText = winnerName + " wins the race!";
        messageTimer = 5f;
    }

    public static string FormatTime(float t)
    {
        int minutes = Mathf.FloorToInt(t / 60f);
        int seconds = Mathf.FloorToInt(t % 60f);
        int tenths = Mathf.FloorToInt((t * 10f) % 10f);
        return minutes.ToString("00") + ":" + seconds.ToString("00") + "." + tenths;
    }

    private bool showBigMap = false;
    void Update()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f) messageText = "";
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            showBigMap = !showBigMap;
            var mini = GameObject.Find("MinimapCamera");
            if (mini != null)
            {
                var cam = mini.GetComponent<Camera>();
                if (cam != null) cam.rect = showBigMap ? new Rect(0.25f, 0.2f, 0.5f, 0.6f) : new Rect(0.78f, 0.70f, 0.20f, 0.28f);
            }
        }
    }

    void OnGUI()
    {
        if (raceManager == null) return;

        GUIStyle label = new GUIStyle(GUI.skin.label);
        label.fontSize = 18;
        label.normal.textColor = Color.white;

        GUIStyle big = new GUIStyle(GUI.skin.label);
        big.fontSize = 48;
        big.alignment = TextAnchor.MiddleCenter;
        big.normal.textColor = Color.yellow;
        big.fontStyle = FontStyle.Bold;

        GUIStyle msg = new GUIStyle(GUI.skin.label);
        msg.fontSize = 24;
        msg.alignment = TextAnchor.MiddleCenter;
        msg.normal.textColor = Color.white;
        msg.fontStyle = FontStyle.Bold;

        // Timer top center
        GUI.Label(new Rect(Screen.width / 2 - 100, 10, 200, 30), "Time: " + FormatTime(raceManager.raceTime), label);
        GUI.Label(new Rect(Screen.width / 2 - 180, 32, 360, 24), "Goal: Finish " + raceManager.totalLaps + " laps first to win   (M = big map)", label);

        DrawPlayerHUD(player1, new Rect(20, 20, 280, 170), "P1 (WASD)", label);
        DrawPlayerHUD(player2, new Rect(Screen.width - 300, 20, 280, 170), "P2 (Arrows)", label);

        if (!string.IsNullOrEmpty(countdownText))
        {
            GUI.Label(new Rect(0, Screen.height / 2 - 50, Screen.width, 100), countdownText, big);
        }

        if (!string.IsNullOrEmpty(messageText) && !showWinner)
        {
            GUI.Label(new Rect(0, Screen.height / 2 + 40, Screen.width, 40), messageText, msg);
        }

        if (showWinner)
        {
            GUI.Box(new Rect(Screen.width / 2 - 220, Screen.height / 2 - 130, 440, 260), "Race Finished");
            GUIStyle winStyle = new GUIStyle(GUI.skin.label);
            winStyle.fontSize = 28;
            winStyle.alignment = TextAnchor.MiddleCenter;
            winStyle.normal.textColor = Color.white;
            winStyle.fontStyle = FontStyle.Bold;
            GUI.Label(new Rect(Screen.width / 2 - 200, Screen.height / 2 - 90, 400, 80), winnerText, winStyle);

            if (GUI.Button(new Rect(Screen.width / 2 - 150, Screen.height / 2 + 10, 140, 40), "Race Again"))
            {
                raceManager.RestartRace();
            }
            if (GUI.Button(new Rect(Screen.width / 2 + 10, Screen.height / 2 + 10, 140, 40), "Main Menu"))
            {
                raceManager.LoadScene("MainMenu");
            }
            if (GUI.Button(new Rect(Screen.width / 2 - 70, Screen.height / 2 + 60, 140, 35), "Track 2"))
            {
                // quick switch: load the other track
                string other = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("Track1") ? "Track2_AuroraRush" : "Track1_StarlightCircuit";
                raceManager.LoadScene(other);
            }
        }
    }

    void DrawPlayerHUD(CarRaceProgress p, Rect area, string name, GUIStyle style)
    {
        if (p == null || p.car == null) return;
        GUI.Box(area, name + " - " + p.car.playerName);
        float y = area.y + 25;
        GUI.Label(new Rect(area.x + 10, y, area.width - 20, 22), "Speed: " + Mathf.RoundToInt(p.car.speedKmh) + " km/h", style); y += 24;
        GUI.Label(new Rect(area.x + 10, y, area.width - 20, 22), "Lap: " + Mathf.Min(p.lap, p.totalLaps) + "/" + p.totalLaps, style); y += 24;
        GUI.Label(new Rect(area.x + 10, y, area.width - 20, 22), "Position: " + (p.position == 1 ? "1st" : "2nd"), style); y += 24;
        string power = p.car.isBoosting ? "NITRO" : (p.car.hasShield ? "SHIELD" : "None");
        GUI.Label(new Rect(area.x + 10, y, area.width - 20, 22), "Power-Up: " + power, style);
    }
}
