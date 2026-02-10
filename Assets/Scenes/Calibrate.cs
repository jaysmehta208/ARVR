using System;
using System.Collections;
using System.Collections.Generic;
using Oculus.Platform;
using TMPro;
using UnityEditor;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public TextMeshProUGUI text1;
    Vector3 firstEdge;
    Vector3 secondEdge;
    int counter = 0;
    GameObject rightController;
    GameObject cube;
    float ymaxc;
    float yminc;
    Bounds bounds;
    float timer = 0f;
    float spawnInterval = 2f;
    public GameObject prefab;
    Vector3 topEdge;
    GameObject cylinder;
    GameObject cylinder1;
    GameObject cylinder2;
    // Start is called before the first frame update
    void Start()
    {
        bounds = gameObject.GetComponent<MeshRenderer>().bounds;
        ymaxc = bounds.max.y;
        yminc = bounds.min.y;
        rightController =  GameObject.Find("RightHandAnchor");
        cube = GameObject.Find("Cube");
        cube.GetComponent<Renderer>().enabled = false;
        cylinder = GameObject.Find("Cylinder");
        cylinder1 = GameObject.Find("Cylinder1");
        cylinder2 = GameObject.Find("Cylinder2");
    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.A) && counter == 0) {
            firstEdge = rightController.transform.position;
            counter = 1 ;
        } else if (OVRInput.GetDown(OVRInput.RawButton.A) && counter == 1) {
            secondEdge = rightController.transform.position;
            counter = 2;
        }
        if (counter == 2) {
            float x = Mathf.Abs(firstEdge.x - secondEdge.x) ;
            float z = Mathf.Abs(firstEdge.z - secondEdge.z);
            float y = Mathf.Abs((firstEdge.y + secondEdge.y) / 2);
            float centerx = (firstEdge.x + secondEdge.x) / 2;
            float centery = y / 2;
            float centerz = (firstEdge.z + secondEdge.z) / 2;
            float actualLength = ymaxc - yminc;
            float newScalex = (x * cube.transform.localScale.x) / actualLength;
            float newScalez = (z * cube.transform.localScale.z) / actualLength;
            float newScaley = ((y * cube.transform.localScale.y) / actualLength) - 0.07f;
            cube.transform.localScale = new Vector3(newScalex, newScaley, newScalez);
            cube.transform.position = new Vector3(centerx, centery, centerz);
            cube.GetComponent<Renderer>().enabled = true;
            counter = 3;
        }    
        if (counter >= 3 && counter < 11) {
            bounds = cube.GetComponent<MeshRenderer>().bounds;
            timer += Time.deltaTime;
            if (timer >= spawnInterval) {
                counter += 1;
                timer = 0f;
                float xPosition = UnityEngine.Random.Range(bounds.min.x, bounds.max.x);
                float zPosition = UnityEngine.Random.Range(bounds.min.z, bounds.max.z);
                float yPosition = bounds.max.y + .02f;
                float yRotation = UnityEngine.Random.Range(0,360);
                Instantiate(prefab, new Vector3(xPosition,yPosition,zPosition),Quaternion.Euler(0, yRotation, 0));
            }
            if (counter == 10) {
                GameObject[] bugs = GameObject.FindGameObjectsWithTag("Bug");
                text1.text = "Game Over";
                foreach (GameObject bug in bugs) {
                    Destroy(bug);
                }
                counter = 11;
            }
        }
        if (counter == 11) {
           text1.text = "Press A to show position of object on table"; 
            if (OVRInput.GetDown(OVRInput.RawButton.A)) {
                topEdge = rightController.transform.position;
                float previousScale = cylinder.transform.localScale.y;
                bounds = cube.GetComponent<MeshRenderer>().bounds;
                float newLength = topEdge.y - bounds.max.y;
                Bounds bounds3 = cylinder.GetComponent<MeshRenderer>().bounds;
                float oldLength = bounds3.max.y - bounds3.min.y;
                float newScaley = (newLength * previousScale) / oldLength;
                cylinder.transform.localScale= new Vector3(cylinder.transform.localScale.x, newScaley, cylinder.transform.localScale.z);
                cylinder.transform.position = new Vector3(topEdge.x, bounds.max.y + newLength/2, topEdge.z);
                cylinder.GetComponent<MeshRenderer>().enabled = true;
                cylinder1.transform.localScale = new Vector3(cylinder1.transform.localScale.x, newScaley, cylinder1.transform.localScale.z);
                cylinder1.transform.position = new Vector3(topEdge.x + 0.10f, bounds.max.y + newLength/2, topEdge.z);
                cylinder1.GetComponent<MeshRenderer>().enabled = true;
                cylinder2.transform.localScale = new Vector3(cylinder2.transform.localScale.x, newScaley, cylinder2.transform.localScale.z);
                cylinder2.transform.position = new Vector3(topEdge.x - 0.10f, bounds.max.y + newLength/2, topEdge.z);
                cylinder2.GetComponent<MeshRenderer>().enabled = true;  
                text1.text = "Press A to start the game";
                counter = 12;
            }
        }
        
    }
}
