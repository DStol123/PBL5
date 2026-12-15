using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HistogramGeneration : MonoBehaviour
{
    private string fileName;
    private Dictionary<int, int> histogram; //Times Visited: Occurrences
    public CaveData CaveData;

    private void Start()
    {
        fileName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".csv";
    }

    public void Initialize()
    {
        InvokeRepeating("FullRecordingProcess", 10f, 10f);
    }

    private void FullRecordingProcess()
    {
        FillData();
        RecordToCSV();
    }

    public void FillData()
    {
        if (CaveData == null || CaveData.activeNodes == null) return;

        histogram = new Dictionary<int, int>();

        foreach(Node node in CaveData.activeNodes)
        {
            if (!node.active) continue;

            int timesVisited = node.timesVisited;

            if (histogram.ContainsKey(timesVisited))
            {
                histogram[timesVisited]++;
                continue;
            }

            histogram.Add(timesVisited, 1);
        }

        int maxValue = MaxValue();

        for(int i = 0; i <= maxValue; i++)
        {
            if (histogram.ContainsKey(i)) continue;

            histogram.Add(i, 0);
        }
    }

    public void RecordToCSV()
    {
        var lines = new List<string> { "Visits,Nodes" };
        lines.AddRange(histogram.Select(kvp => $"{kvp.Key},{kvp.Value}"));

        File.WriteAllLines(fileName, lines);
    }

    private int MaxValue()
    {
        int maxValue = 0;

        foreach(int value in histogram.Keys)
        {
            if (value <= maxValue) continue;

            maxValue = value;
        }

        return maxValue;
    }
}
