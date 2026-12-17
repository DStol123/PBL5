using UnityEngine;
using System.Collections.Generic;
using Unity.Hierarchy;

public class TimeRecorder : MonoBehaviour
{
    private float timeAtStart;
    private List<float> timesToFindObjects;

    public bool Started;

    private void Awake()
    {
        Started = false;
        timesToFindObjects = new List<float>();
    }

    public void StartTimer()
    {
        if (Started) return;
        
        timeAtStart = Time.time;

        Started = true;
    }

    public void RecordMilestoneTime()
    {
        timesToFindObjects.Add(Time.time - timeAtStart);
    }

    public List<float> Times
    {
        get { return timesToFindObjects; }
    }
}
