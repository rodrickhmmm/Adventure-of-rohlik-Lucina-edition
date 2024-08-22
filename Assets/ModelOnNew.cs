using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ModelOnNew : MonoBehaviour {
	[SerializeField] GameObject object3d;
	[SerializeField] GameObject text;
	[SerializeField] bool simulateold; 
	// Use this for initialization
	void Awake () {
		bool load3D = false;
#if UNITY_N3DS || !UNITY_EDITOR
		load3D = UnityEngine.N3DS.Application.isRunningAsExtApplication;
#else
		load3D = true;
#endif
		if(simulateold) load3D = false;
		if(load3D) {
			text.GetComponent<Text>().text = "3D Pecivo";
			Destroy(this.gameObject);
		}
		else {
			GetComponent<MeshRenderer>().enabled = true;
			text.GetComponent<Text>().text = "Prerendered Pecivo";
			Destroy(object3d);
		}
	}
}
