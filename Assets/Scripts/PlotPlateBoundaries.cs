using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotPlateBoundaries : MonoBehaviour {

    public TextAsset plateBoundaryFile;

	// Use this for initialization
	void Start () {
        var textData = plateBoundaryFile.text.Split("p\n"[0]);
        for (int i = 1; i < textData.Length; i++)
        {
            var listData = textData[i].Split("\n"[0]);
            Debug.Log(listData[0] + " " + listData[1]);
        }
        
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
