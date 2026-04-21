using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HoloToolkit.Unity.InputModule;

public class DisplayLabel : MonoBehaviour, IFocusable {

    public GameObject label;

    public void OnFocusEnter()
    {
        label.GetComponent<Renderer>().enabled = true;
    }

    public void OnFocusExit()
    {
        label.GetComponent<Renderer>().enabled = false;
    }
}
