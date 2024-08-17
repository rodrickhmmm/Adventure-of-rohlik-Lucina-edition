using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class musicmanager : MonoBehaviour {

	static bool playing = false;
	// Use this for initialization
	void Start() {
		Debug.Log("Start");

        if (playing) {
			Debug.Log("Destroy");
			Destroy(this.gameObject);
			return;
		}
		playing = true;
		DontDestroyOnLoad (this);
	}
}
