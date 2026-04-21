using AssetBundles;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AusSearch : MonoBehaviour {

	// Use this for initialization
	void Start () {
        StartCoroutine(newSearch());
    }

    private IEnumerator newSearch()
    {
        WWW www = new WWW("http://www.ausgeol.org/geolsitelist/?visType=3D&site__istartswith=&desc__icontains=&lithology=&keywords=&search=Filter");
        yield return www;
        Debug.Log(Utility.GetPlatformName());
    }

    // Update is called once per frame
    void Update () {
		
	}
}





