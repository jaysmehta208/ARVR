using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Redirection : MonoBehaviour
{
    public TextMeshProUGUI text1;
    GameObject cylinder1;
    GameObject cylinder2;
    int counter = 0;
    GameObject r2;
    GameObject r3;
    // Start is called before the first frame update
    void Start()
    {
        cylinder1 = GameObject.Find("Cylinder1");
        cylinder2 = GameObject.Find("Cylinder2");
        cylinder1.GetComponent<MeshRenderer>().enabled = false;
        cylinder2.GetComponent<MeshRenderer>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;
        r2 = GameObject.Find("RightHandAnchor");
        
    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.A) && counter == 0 && cylinder2.GetComponent<MeshRenderer>().enabled) {
            counter = 1;
        } 
        if (counter == 1) {
            text1.text = "";
            Vector3 straightVector = transform.position - r2.transform.position;
            Vector3 leftVector = cylinder2.transform.position - r2.transform.position;
            float angle = Vector3.Angle(leftVector, straightVector);
            float tan = Mathf.Tan(angle);
           
            float newX = r2.transform.position.x + (r2.transform.position.z - transform.position.z) * tan;
            // text1.text = newX + "";
            r2.transform.position = new Vector3(newX + 1f, r2.transform.position.y, r2.transform.position.z);

        }
    }
}
