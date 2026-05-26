using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
  public float BestLapTime { get; private set; } = Mathf.Infinity;

  public float LastLapTime { get; private set; } = 0;
  public float CurrentLapTime { get; private set; } = 0;
  public int CurrentLap { get; private set; } = 0;

  private float lapTimerTimestamp;
  private int lastCheckpointPassed = 0;

  private Transform checkpointsParent;
  private int checkpointCount;
  private int checkpointLayer;

  void Awake() {
    checkpointsParent = GameObject.Find("Checkpoints").transform;
    checkpointCount = checkpointsParent.childCount;
    checkpointLayer = LayerMask.NameToLayer("Checkpoint");

    // Load persisted best lap time
    if (GameManager.Instance != null)
    {
      BestLapTime = GameManager.Instance.LoadBestLapTime();
    }
  }

  void StartLap() {
    Debug.Log("StartLap!");
    CurrentLap++;
    lastCheckpointPassed = 1;
    lapTimerTimestamp = Time.time;
  }

  void EndLap() {
    LastLapTime = Time.time - lapTimerTimestamp;
    BestLapTime = Mathf.Min(LastLapTime, BestLapTime);

    // Persist best lap time
    if (GameManager.Instance != null)
    {
      GameManager.Instance.SaveBestLapTime(BestLapTime);
    }

    Debug.Log("Lap time was " + LastLapTime);
    Debug.Log("Best time is " + BestLapTime);
  }

  void OnTriggerEnter(Collider collider) {
    if(collider.gameObject.layer == checkpointLayer) {
      if(collider.gameObject.name == "1") {
        if(lastCheckpointPassed == checkpointCount)
          EndLap();
        StartLap();
      }
      else if(collider.gameObject.name == (lastCheckpointPassed+1).ToString())
        lastCheckpointPassed++;
    }
  }

  void Update() {
    CurrentLapTime = lapTimerTimestamp > 0 ? Time.time - lapTimerTimestamp : 0;
  }
}
