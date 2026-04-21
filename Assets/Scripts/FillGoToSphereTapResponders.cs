using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HoloToolkit.Unity.InputModule.Tests;

public class FillGoToSphereTapResponders : MonoBehaviour {

	// Use this for initialization
	void Start () {
        //GameObject[] gos = GameObject.FindGameObjectsWithTag("goToSphere");
        TapResponderWithComponent[] trwcs = this.GetComponentsInChildren<TapResponderWithComponent>();
        GameObject earthObject = GameObject.FindGameObjectWithTag("Earth");
        foreach (var trwc in trwcs)
        {
            trwc.TurnOffObject = this.transform.parent.gameObject;
            //Debug.Log(earthObject.GetComponent<CreateIcons>().targetObjects);
            //foreach (var go in earthObject.GetComponent<CreateIcons>().targetObjects)
            //{
            //    if (trwc.gameObject.name == go.name)
            //    {
            //        trwc.GoToObject = go;
            //    }
            //}
        }
    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
