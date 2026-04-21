using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleObject : MonoBehaviour {

    bool foundObject = false;
    Vector3 startScale;
    Vector3 startPosition;
    public Vector3 endPosition = new Vector3(0,0,0);

    // Use this for initialization
    void Start () {

	}
	
	// Update is called once per frame
	void Update () {
        GameObject targetObject = GameObject.FindGameObjectWithTag("scalable");


        if (targetObject == null)
        {
            foundObject = false;
        }

        if (targetObject != null && foundObject == false)
        {
            startScale = targetObject.transform.localScale;
            startPosition = targetObject.transform.position;
            foundObject = true;
        }

        if (foundObject == true)
        {
            float scaleValue = float.Parse(this.GetComponent<TextMesh>().text);

            targetObject.transform.localScale = startScale / scaleValue;
            targetObject.transform.position = Vector3.Lerp(startPosition, endPosition, scaleValue / 10);
        }

	}
}
