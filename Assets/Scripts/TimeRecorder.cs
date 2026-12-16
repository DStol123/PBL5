using UnityEngine;
using System.Collections.Generic;
using Unity.Hierarchy;

public class TimeRecorder : MonoBehaviour
{
    private float timeAtStart;
    private List<float> timesToFindObjects;

    private void Awake()
    {
        timesToFindObjects = new List<float>();
    }

    public void StartTimer()
    {
        timeAtStart = Time.time;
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
