using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class Redirection1 : MonoBehaviour
{
    // Start is called before the first frame update
    Vector3 orientation;
    Vector3 currentOrientation;
    GameObject rig;
    float angle;
    float interval = 3f;
    float timer = 0f;
    float speed = 3f;
    Boolean isrotating = false;
    void Start()
    {
        rig = GameObject.Find("OVRCameraRig");
        currentOrientation = rig.transform.forward;
    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.A)) {
            isrotating = false;
            speed = 3f;
        } else if (OVRInput.GetDown(OVRInput.RawButton.B)) {
            isrotating = true;
        } else if (OVRInput.GetDown(OVRInput.RawButton.X)) {
            isrotating = false;
            speed = 15f;
        }
        if (!isrotating) {
            orientation = transform.forward;
            angle = Vector3.SignedAngle(orientation, currentOrientation, Vector3.up);
            if (angle > 45f || angle < -45f) {
                timer += Time.deltaTime;
                if (timer > interval) {
                    timer = 0f;
                    isrotating = true;
                    StartCoroutine(RotateCamera());
                   
                }
            }
        }
        
      

    }


    IEnumerator RotateCamera()
    {
        Quaternion targetRotation = Quaternion.LookRotation(transform.forward, Vector3.up);

        while (Quaternion.Angle(rig.transform.rotation, targetRotation) > 1f)
        {
            rig.transform.rotation = Quaternion.RotateTowards(rig.transform.rotation, targetRotation, speed * Time.deltaTime);
            yield return null;
        }

        currentOrientation = rig.transform.forward;
        isrotating = false;
    }
}
