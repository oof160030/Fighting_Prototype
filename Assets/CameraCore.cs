using UnityEngine;

public enum CameraMode { TRACKING, FOCUS_ONE, FOCUS_TWO }
public class CameraCore : MonoBehaviour
{
    public CameraMode CM;
    public GameObject subject1, subject2;
    public float camElevation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        switch(CM)
        {
            case CameraMode.TRACKING:
                Vector2 mid = (subject1.transform.position + subject2.transform.position) / 2;
                transform.position = new Vector3(0, camElevation, -10) + (Vector3)mid;
                break;

            case CameraMode.FOCUS_ONE:
                transform.position = new Vector3(0, camElevation, -10) + subject1.transform.position;
                break;

            case CameraMode.FOCUS_TWO:
                transform.position = new Vector3(0, camElevation, -10) + subject2.transform.position;
                break;
        }
    }
}
