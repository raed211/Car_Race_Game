using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    [Header("Race")]
    public string trackName = "Track";
    public int totalLaps = 3;
    public List<Checkpoint> checkpoints = new List<Checkpoint>();
    public List<CarRaceProgress> cars = new List<CarRaceProgress>();

    [Header("State")]
    public bool raceStarted = false;
    public bool raceFinished = false;
    public float raceTime = 0f;
    public float countdownValue = 3f;
    public string winnerName = "";

    [Header("UI")]
    public RaceHUD hud;
    public PauseMenu pauseMenu;

    [Header("Audio")]
    public AudioSource uiAudio;
    public AudioClip countdownClip;
    public AudioClip goClip;
    public AudioClip winClip;

    private bool countdownRunning = false;

    void Start()
    {
        Time.timeScale = 1f;
        // Auto-find if not wired
        if (checkpoints.Count == 0)
            checkpoints = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).OrderBy(c => c.index).ToList();
        if (cars.Count == 0)
            cars = FindObjectsByType<CarRaceProgress>(FindObjectsSortMode.None).ToList();

        foreach (var car in cars)
        {
            car.raceManager = this;
            car.totalLaps = totalLaps;
            car.lap = 1;
            car.currentCheckpoint = 0;
            car.finished = false;
            if (car.car != null) car.car.canControl = false;
        }

        StartCoroutine(CountdownRoutine());
    }

    void Update()
    {
        if (RaceInput.PausePressed() && !raceFinished)
        {
            if (pauseMenu != null) pauseMenu.TogglePause();
        }

        if (raceStarted && !raceFinished)
        {
            raceTime += Time.deltaTime;
            UpdatePositions();
        }
    }

    IEnumerator CountdownRoutine()
    {
        countdownRunning = true;
        raceStarted = false;
        yield return new WaitForSeconds(0.5f);

        if (hud != null) hud.ShowCountdown("3");
        if (uiAudio != null && countdownClip != null) uiAudio.PlayOneShot(countdownClip);
        yield return new WaitForSeconds(1f);
        if (hud != null) hud.ShowCountdown("2");
        if (uiAudio != null && countdownClip != null) uiAudio.PlayOneShot(countdownClip);
        yield return new WaitForSeconds(1f);
        if (hud != null) hud.ShowCountdown("1");
        if (uiAudio != null && countdownClip != null) uiAudio.PlayOneShot(countdownClip);
        yield return new WaitForSeconds(1f);

        if (hud != null) hud.ShowCountdown("GO!");
        if (uiAudio != null && goClip != null) uiAudio.PlayOneShot(goClip);
        raceStarted = true;
        if (hud != null) hud.ShowMessage("Complete " + totalLaps + " laps first to WIN! Follow the checkpoints.");
        foreach (var car in cars)
        {
            if (car.car != null) car.car.canControl = true;
        }

        yield return new WaitForSeconds(1f);
        if (hud != null) hud.HideCountdown();
        countdownRunning = false;
    }

    void UpdatePositions()
    {
        var ordered = cars.OrderByDescending(c => c.GetProgressScore()).ToList();
        for (int i = 0; i < ordered.Count; i++)
        {
            ordered[i].position = i + 1;
        }
    }

    public void OnLapCompleted(CarRaceProgress car)
    {
        if (hud != null) hud.ShowLapMessage(car.car.playerName, Mathf.Min(car.lap, totalLaps), totalLaps);
    }

    public void OnCarFinished(CarRaceProgress car)
    {
        UpdatePositions();
        if (!raceFinished)
        {
            raceFinished = true;
            winnerName = car.car != null ? car.car.playerName : car.name;
            if (uiAudio != null && winClip != null) uiAudio.PlayOneShot(winClip);
            // Let the other car keep driving for a moment? No, stop both for clarity.
            foreach (var c in cars)
            {
                if (c.car != null) c.car.canControl = false;
            }
            if (hud != null) hud.ShowWinner(winnerName, raceTime);
        }
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
