using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateStars : MonoBehaviour {

    public GameObject starPrefab;
    public GameObject labelPrefab;
    public TextAsset starData;

    private float t;
    private float r;
    private float g;
    private float b;
    private float bv;

    // Use this for initialization
    void Start () {
        var individualStars = starData.text.Split("\n"[0]);
        for (int i = 1; i < individualStars.Length - 1; i++)
        {
            var dataList = individualStars[i].Split(","[0]);
            float dist = float.Parse(dataList[9]);
            float ra = float.Parse(dataList[7]);
            float dec = float.Parse(dataList[8]);

            if (dataList[16].Length > 0)
            {
                bv = float.Parse(dataList[16]);
            }
            else
            {
                bv = 0f;
            }

            float x = float.Parse(dataList[17]); 
            float z = float.Parse(dataList[18]); 
            float y = float.Parse(dataList[19]); 

            Color rgb = bv2rgb(bv);

            GameObject newStar = GameObject.Instantiate(starPrefab, new Vector3(x, y, z), Quaternion.identity);
            newStar.transform.parent = this.transform;
            newStar.GetComponent<ParticleSystem>().startColor = rgb;

            if (dataList[6].Length > 0)
            {
                newStar.AddComponent<SphereCollider>().radius = 0.25f;
                GameObject label = GameObject.Instantiate(labelPrefab, newStar.transform);
                label.GetComponent<TextMesh>().text = dataList[6];
            }
        }
	}

    // Update is called once per frame
    void Update()
    {
        float cameraDistance = Vector3.Distance(Camera.main.transform.position, Vector3.zero);
        if (cameraDistance > 0)
        {
            this.transform.localScale = Vector3.one / cameraDistance;
            
        }
    }

    Color bv2rgb(float bv)    // RGB <0,1> <- BV <-0.4,+2.0> [-]
    {
        
        if (bv < -0.4f)
        {
            bv = -0.4f;
        }
        if (bv > 2.0f)
        {
            bv = 2.0f;
        }

        if ((bv >= -0.40) && (bv < 0.00))
        {
            t = (bv + 0.40f) / (0.00f + 0.40f);
            r = 0.61f + (0.11f * t) + (0.1f * t * t);
        }
        else if ((bv >= 0.00f) && (bv < 0.40f))
        {
            t = (bv - 0.00f) / (0.40f - 0.00f);
            r = 0.83f + (0.17f * t);
        }
        else if ((bv >= 0.40f) && (bv < 2.10f))
        {
            t = (bv - 0.40f) / (2.10f - 0.40f);
            r = 1.00f;
        }

        if ((bv >= -0.40f) && (bv < 0.00f))
        {
            t = (bv + 0.40f) / (0.00f + 0.40f);
            g = 0.70f + (0.07f * t) + (0.1f * t * t);
        }
        else if ((bv >= 0.00f) && (bv < 0.40f))
        {
            t = (bv - 0.00f) / (0.40f - 0.00f);
            g = 0.87f + (0.11f * t);
        }
        else if ((bv >= 0.40f) && (bv < 1.60f))
        {
            t = (bv - 0.40f) / (1.60f - 0.40f);
            g = 0.98f - (0.16f * t);
        }
        else if ((bv >= 1.60f) && (bv < 2.00f))
        {
            t = (bv - 1.60f) / (2.00f - 1.60f);
            g = 0.82f - (0.5f * t * t);
        }

        if ((bv >= -0.40f) && (bv < 0.40f))
        {
            t = (bv + 0.40f) / (0.40f + 0.40f);
            b = 1.00f;
        }
        else if ((bv >= 0.40f) && (bv < 1.50f))
        {
            t = (bv - 0.40f) / (1.50f - 0.40f);
            b = 1.00f - (0.47f * t) + (0.1f * t * t);
        }
        else if ((bv >= 1.50f) && (bv < 1.94f))
        {
            t = (bv - 1.50f) / (1.94f - 1.50f);
            b = 0.63f - (0.6f * t * t);
        }
        

        return new Color(r, g, b);
    }
}
