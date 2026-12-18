using TMPro;
using UnityEngine;

public class HuntManager : MonoBehaviour
{
    public int ObjectsToFind;
    private int objectsFound;
    [SerializeField] TimeRecorder timeRecorder;
    [SerializeField] HistogramGeneration histogramGenerator;

    [SerializeField] private TMP_Text ScavengerHuntText; 

    private void Start()
    {
        ObjectsFound = 0;
    }

    public int ObjectsFound
    {
        get { return objectsFound; }
        set {
            if(value > objectsFound)
            {
                timeRecorder.RecordMilestoneTime();
            }

            objectsFound = value;
            if(objectsFound >= ObjectsToFind && objectsFound != 0)
            {
                histogramGenerator.FullRecordingProcess();
                ScavengerHuntText.text = "All Objects Found!";
                return;
            }
            ScavengerHuntText.text = "Found: " + objectsFound + "/" + ObjectsToFind;
        }
    }

    public TimeRecorder TimeRecorder
    {
        get { return timeRecorder; }
    }
}
