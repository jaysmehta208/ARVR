using System;
using UnityEngine;

public class Proximity : MonoBehaviour
{
    public float xdistanceBetweenObjects0and1;
    public float ydistanceBetweenObjects0and1;
    public float zdistanceBetweenObjects0and1;
    public float xdistanceBetweenObjects0and2;
    public float ydistanceBetweenObjects0and2;
    public float zdistanceBetweenObjects0and2;
    public float xdistanceBetweenObjects1and3;
    public float ydistanceBetweenObjects1and3;
    public float zdistanceBetweenObjects1and3;
    Vector3 p3EulerAngles; 
    Vector3 p2EulerAngles;
    Vector3 p1EulerAngles;
    Vector3 pEulerAngles;
    GameObject p1 = null;
    GameObject p2 = null;
    GameObject p3 = null;
    GameObject sphere = null;
    GameObject lp = null;
    // Start is called before the first frame update
    void Start()
    {
        p1 = GameObject.Find("Frame1");
        p2 = GameObject.Find("Frame2");
        p3 = GameObject.Find("Frame3");
        sphere = GameObject.Find("Sphere"); 
        lp = GameObject.Find("LaserPointer");
        sphere.SetActive(false);
    }

    // Update is called once per frame
    
    void Update()
    {       
        if (lp.activeSelf == false && OVRInput.Get(OVRInput.RawButton.B)) {
            lp.SetActive(true);
        }
        xdistanceBetweenObjects0and1 = transform.position.x - p1.transform.position.x;
        zdistanceBetweenObjects0and1 = transform.position.z - p1.transform.position.z;
        ydistanceBetweenObjects0and1 = transform.position.y - p1.transform.position.y; 

        p1EulerAngles = p1.transform.eulerAngles; 
        pEulerAngles = transform.eulerAngles;
        p2EulerAngles = p2.transform.eulerAngles;
        p3EulerAngles = p3.transform.eulerAngles;


        xdistanceBetweenObjects0and2 = transform.position.x - p2.transform.position.x;
        zdistanceBetweenObjects0and2 = transform.position.z - p2.transform.position.z;
        ydistanceBetweenObjects0and2 = transform.position.y - p2.transform.position.y;

        xdistanceBetweenObjects1and3 = p1.transform.position.x - p3.transform.position.x;
        zdistanceBetweenObjects1and3 = p1.transform.position.z - p3.transform.position.z;
        ydistanceBetweenObjects1and3 = p1.transform.position.y - p3.transform.position.y;


        if ((ydistanceBetweenObjects0and1 < .02f && ydistanceBetweenObjects0and1 > -.02f) 
            && (zdistanceBetweenObjects0and1 < .02f && zdistanceBetweenObjects0and1 > -.02f) 
            && (xdistanceBetweenObjects0and1 < .35f && xdistanceBetweenObjects0and1 > 0.20f) 
            && (pEulerAngles.y - p1EulerAngles.y <= 15f || pEulerAngles.y - p1EulerAngles.y >= 345f)
            && (ydistanceBetweenObjects0and2 < .02f && ydistanceBetweenObjects0and2 > -.02f) 
            && (zdistanceBetweenObjects0and2 < .35f && zdistanceBetweenObjects0and2 > 0.20f) 
            && (xdistanceBetweenObjects0and2 < .02f && xdistanceBetweenObjects0and2 > -0.02f) 
            && (pEulerAngles.y - p2EulerAngles.y <= 15f || pEulerAngles.y - p2EulerAngles.y >= 345f)
            && (ydistanceBetweenObjects1and3 < .02f && ydistanceBetweenObjects1and3 > -.02f) 
            && (zdistanceBetweenObjects1and3 < .35f && zdistanceBetweenObjects1and3 > 0.20f) 
            && (xdistanceBetweenObjects1and3 < .02f && xdistanceBetweenObjects1and3 > -0.02f) 
            && (p1EulerAngles.y - p3EulerAngles.y <= 15f || p1EulerAngles.y - p3EulerAngles.y >= 345f)) {
            sphere.SetActive(true);
        }
    }
}
