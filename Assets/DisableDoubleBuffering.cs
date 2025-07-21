using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableDoubleBuffering : MonoBehaviour {
	void Start () {
		QualitySettings.vSyncCount = 0;
	}
}
