using UnityEngine;

[RequireComponent(typeof(ArcadeCarController))]
public class CarRaceProgress : MonoBehaviour
{
    public int currentCheckpoint = 0;
    public int lap = 1;
    public int totalLaps = 3;
    public int position = 1;
    public bool finished = false;
    public float finishTime = 0f;

    public Transform respawnPoint;
    public float fallY = -10f;

    [HideInInspector] public ArcadeCarController car;
    [HideInInspector] public RaceManager raceManager;

    private float lastCheckpointTime = -999f;

    void Awake()
    {
        car = GetComponent<ArcadeCarController>();
    }

    void Start()
    {
        if (respawnPoint == null)
        {
            // default respawn at starting position
            GameObject go = new GameObject(name + "_RespawnPoint");
            go.transform.position = transform.position + Vector3.up * 1.5f;
            go.transform.rotation = transform.rotation;
            respawnPoint = go.transform;
        }
    }

    void Update()
    {
        if (finished) return;
        if (transform.position.y < fallY)
        {
            Respawn();
        }
    }

    public void ReachCheckpoint(Checkpoint cp)
    {
        if (finished || cp == null || raceManager == null) return;
        if (!raceManager.raceStarted) return;

        int expected = (currentCheckpoint + 1) % raceManager.checkpoints.Count;

        // finish line logic
        if (cp.isFinishLine && cp.index == 0)
        {
            if (currentCheckpoint == raceManager.checkpoints.Count - 1)
            {
                lap++;
                currentCheckpoint = 0;
                lastCheckpointTime = Time.time;
                raceManager.OnLapCompleted(this);
                if (lap > totalLaps)
                {
                    finished = true;
                    finishTime = raceManager.raceTime;
                    raceManager.OnCarFinished(this);
                }
                return;
            }
            // crossing start line before completing loop is ignored (except initial)
            return;
        }

        if (cp.index == expected)
        {
            currentCheckpoint = cp.index;
            lastCheckpointTime = Time.time;
            respawnPoint.position = cp.transform.position + Vector3.up * 1.5f;
            respawnPoint.rotation = cp.transform.rotation;
        }
    }

    public void Respawn()
    {
        car.ResetMotion();
        Vector3 pos = respawnPoint != null ? respawnPoint.position : Vector3.up * 2f;
        Quaternion rot = respawnPoint != null ? respawnPoint.rotation : Quaternion.identity;
        transform.SetPositionAndRotation(pos, rot);
        car.ResetMotion();
    }

    public float GetProgressScore()
    {
        // higher is better: laps * checkpointCount + currentCheckpoint + distance to next
        int cpCount = (raceManager != null && raceManager.checkpoints.Count > 0) ? raceManager.checkpoints.Count : 1;
        float score = (lap - 1) * cpCount + currentCheckpoint;
        // add small distance contribution toward next checkpoint
        if (raceManager != null && raceManager.checkpoints.Count > 0)
        {
            int next = (currentCheckpoint + 1) % raceManager.checkpoints.Count;
            Transform nextCp = raceManager.checkpoints[next].transform;
            float dist = Vector3.Distance(transform.position, nextCp.position);
            score += Mathf.Clamp01(1f - (dist / 200f)) * 0.5f;
        }
        if (finished) score += 10000f - finishTime; // finished cars rank by finish time
        return score;
    }
}
