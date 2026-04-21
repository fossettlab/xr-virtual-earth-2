using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateField : MonoBehaviour {

    public GameObject FieldNode;

	// Use this for initialization
	void Start () {
        for (float i = -10; i < 10.1f; i+=0.5f)
        {
            for (float j = -10; j < 10.1f; j+=0.5f)
            {
                for (float k = -10; k < 10.1f; k += 0.5f)
                {
                    GameObject newFieldNode = GameObject.Instantiate(FieldNode, new Vector3(i, j, k), Quaternion.identity);
                    newFieldNode.transform.parent = this.transform;
                }
            }
        }
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
