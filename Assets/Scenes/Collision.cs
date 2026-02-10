using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class Collision : MonoBehaviour
{
    public TextMeshProUGUI text1;
    GameObject cube;
    CharacterController characterController;
    float speed = 1f;
    int counter = 0;
    Vector3 motion;
    Bounds bounds;
    AudioSource audioData;
    // Start is called before the first frame update
    void Start()
    {
        cube = GameObject.Find("Cube");
        characterController = GetComponent<CharacterController>();
        audioData = GetComponent<AudioSource>();
        text1 = FindObjectOfType<TextMeshProUGUI >();
    }

    // Update is called once per frame
    void Update()
    {
        if (counter == 0 ) {
            bounds = cube.GetComponent<MeshRenderer>().bounds;
            motion = speed * Time.deltaTime * transform.forward;
            counter = 1;
        }
        if (counter == 1) {
            characterController.Move(motion);
            if (transform.position.x >= bounds.max.x || transform.position.x <= bounds.min.x || transform.position.z >= bounds.max.z || transform.position.z <= bounds.min.z) {
                motion = -1 * motion;
            } 
        }
    }
    
    void OnCollisionEnter(UnityEngine.Collision collision)
    {
        if (collision.gameObject.name == "RightHandAnchor" ) {
            AudioSource.PlayClipAtPoint(audioData.clip, transform.position);
            text1.text = (Int32.Parse(text1.text.ToString()) + 1).ToString();
            counter = 2;
            Destroy(gameObject);
        } else if (collision.gameObject.CompareTag("Bug")){
            motion = -1 * motion;
        }
    }

}
