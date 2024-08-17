using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleScreenActivator : MonoBehaviour {

	[SerializeField] List<GameObject> gameObjects;
	[SerializeField] float timeToActivate;
    [SerializeField] float currentTime;
    [SerializeField] AudioSource audioSource;
	bool skipped = false;

    // Use this for initialization
    void Start () {
		foreach (var gameObject in gameObjects) { 
			gameObject.SetActive(false);
		}
	}
	
	// Update is called once per frame
	void Update () {
		currentTime += Time.deltaTime;
		bool skip;
		#if UNITY_N3DS && !UNITY_EDITOR
		skip = UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.A); 
#else 
		skip = Input.GetKeyDown(KeyCode.Space);
# endif
		if ((currentTime > timeToActivate|| skip) && !skipped) {
			skipped = true;
            foreach (var gameObject in gameObjects) {
                gameObject.SetActive(true);
            }
			if (skip) {
				audioSource.time = timeToActivate;
			}
		}
	}
}
