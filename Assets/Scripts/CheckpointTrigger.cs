using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    public Checkpoint checkpoint;

    void Reset()
    {
        checkpoint = GetComponent<Checkpoint>();
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Awake()
    {
        if (checkpoint == null) checkpoint = GetComponent<Checkpoint>();
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        var progress = other.GetComponentInParent<CarRaceProgress>();
        if (progress != null && checkpoint != null)
        {
            progress.ReachCheckpoint(checkpoint);
        }
    }
}
