using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrintBufferSize : MonoBehaviour {
	void Update () {
		Debug.Log("Frame buffering size: " + QualitySettings.vSyncCount);
	}
}
