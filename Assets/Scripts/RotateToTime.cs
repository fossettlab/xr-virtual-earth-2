//Written by Martin Pratt, Fossett Lab for Virtual Planetary Exploration
//Washington University in St. Louis
//

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


public class RotateToTime : MonoBehaviour {

    public GameObject resetButton;

	// Use this for initialization
	void Start () {
        float hh = DateTime.UtcNow.Hour;
        float mm = DateTime.UtcNow.Minute;
        float rotAngle = ((180-(hh - (mm / 60))) / 24) * 360;
        transform.Rotate(new Vector3(0, rotAngle, 0), Space.Self);

        resetButton.GetComponent<TapReset>().originalPosition = transform.eulerAngles;
        resetButton.GetComponent<TapReset>().resetObject = this.gameObject;
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
