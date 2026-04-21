using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VectorFieldValue : MonoBehaviour {

    public Vector3 directionValue = new Vector3(1, 1, 1);
    public float magnitude = 1f;

	// Use this for initialization
	void Start () {
		directionValue = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f));
        magnitude = Random.Range(0.0f, 5.0f);
    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
