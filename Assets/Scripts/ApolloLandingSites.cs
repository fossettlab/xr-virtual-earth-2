using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HoloToolkit.Unity.InputModule.Tests;

public class ApolloLandingSites : MonoBehaviour {
    public TextAsset landerInfo;
    public GameObject locationSphere;
    
	// Use this for initialization
	void Start () {
        var landerList = landerInfo.text.Split("\n"[0]);
        for (int i = 0; i < landerList.Length; i++)
        {
            var dataList = landerList[i].Split("\t"[0]);

            float xpos = 1f * Mathf.Cos(float.Parse(dataList[1]) * Mathf.Deg2Rad) * Mathf.Cos((float.Parse(dataList[2]) - 90) * Mathf.Deg2Rad) * -1;
            float zpos = 1f * Mathf.Cos(float.Parse(dataList[1]) * Mathf.Deg2Rad) * Mathf.Sin((float.Parse(dataList[2]) - 90) * Mathf.Deg2Rad) * -1;
            float ypos = 1f * Mathf.Sin(float.Parse(dataList[1]) * Mathf.Deg2Rad);

            GameObject newLander = GameObject.Instantiate(locationSphere);
            newLander.transform.parent = this.transform;
            newLander.transform.localScale = new Vector3(0.03f, 0.03f, 0.03f);
            newLander.transform.localPosition = new Vector3(xpos, ypos, zpos);
            newLander.AddComponent<SphereCollider>();
            
            newLander.GetComponentInChildren<TextMesh>().text = dataList[0];

            if (dataList[0] == "Apollo 17")
            {
                newLander.AddComponent<TapResponderWithComponent>();
                newLander.GetComponent<SphereCollider>().radius = 10;
                newLander.GetComponent<TapResponderWithComponent>().GoToObject = GameObject.Find("ObjectStage");
                newLander.GetComponentInChildren<TapResponderWithComponent>().TurnOffObject = GameObject.Find("SceneObjects");
                newLander.GetComponent<TapResponderWithComponent>().modelDownloader = GameObject.Find("ModelDownloader");
                newLander.GetComponent<TapResponderWithComponent>().isAssetBundle = true;
                newLander.GetComponent<TapResponderWithComponent>().assetName = "Apollo17";
                newLander.GetComponent<TapResponderWithComponent>().assetBundleName = "apollo17-bundle";
                newLander.GetComponent<TapResponderWithComponent>().assetTitle = "Apollo 17 landing site";
            }

            if (i < 6)
            {
                newLander.GetComponent<Renderer>().material.color = Color.blue;
            }
        }
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
