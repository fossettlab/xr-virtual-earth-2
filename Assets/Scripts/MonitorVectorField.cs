using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonitorVectorField : MonoBehaviour {

    GameObject[] particleObject;
    Vector3 nodePosition;

	// Use this for initialization
	void Start () {
        particleObject = GameObject.FindGameObjectsWithTag("Player");
        nodePosition = this.transform.position;
	}
	
	// Update is called once per frame
	void Update () {
        foreach (var go in particleObject)
        {
            if (Vector3.Distance(go.transform.position, nodePosition) < 0.25f)
            {
                go.GetComponent<ConstantForce>().force = this.GetComponent<VectorFieldValue>().directionValue * this.GetComponent<VectorFieldValue>().magnitude;
            }
        }
        
	}
}
