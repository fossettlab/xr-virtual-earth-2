using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnOfEarth : MonoBehaviour {

    public void SwitchCurrentEarthOff()
    {
        GameObject earth = GameObject.FindGameObjectWithTag("Earth");
        if (earth)
        {
            earth.SetActive(false);
        }
        GameObject intEarth = GameObject.FindGameObjectWithTag("InteriorEarth");
        if (intEarth)
        {
            intEarth.SetActive(false);
        }
        GameObject NASAGIBSEarth = GameObject.FindGameObjectWithTag("NASAGIBSEarth");
        if (NASAGIBSEarth)
        {
            NASAGIBSEarth.SetActive(false);
        }
    }

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
