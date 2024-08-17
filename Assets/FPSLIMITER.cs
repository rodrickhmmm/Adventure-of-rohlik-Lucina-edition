using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FPSLIMITER : MonoBehaviour {

	// Use this for initialization
	void Awake () {
# if UNITY_EDITOR
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 60;
# endif
	}
}
