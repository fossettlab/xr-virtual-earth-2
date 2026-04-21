using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoloSphereController : MonoBehaviour {

    Color matColor;

	// Use this for initialization
	void Start () {
        matColor = GetComponent<Renderer>().material.color;

    }
	
	// Update is called once per frame
	void Update () {
        transform.localScale = new Vector3(Mathf.PingPong(Time.time, 0.25f), Mathf.PingPong(Time.time, 0.25f), Mathf.PingPong(Time.time, 0.25f));
        matColor = new Color(matColor.r, matColor.g, matColor.b, Mathf.PingPong(Time.time, 1.1f));
    }
}
