using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class load : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	float time = 0;
	[SerializeField] int scene;
	bool sceneLoading = false;

	// Update is called once per frame
	void Update () {
		time += Time.deltaTime;
		if (time > 15) {
			Debug.Log(time);
			if (!sceneLoading) {
				var async = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
				async.allowSceneActivation = true;
				sceneLoading = true;
			}
		}			
	}
}
