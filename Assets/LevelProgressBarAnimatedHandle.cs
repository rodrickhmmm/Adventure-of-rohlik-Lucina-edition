using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelProgressBarAnimatedHandle : MonoBehaviour {
	[SerializeField] private float timeBetweenChanges = 0.2f;
	[SerializeField] private float timeSinceLastChange = 0.0f;
	[SerializeField] private UnityEngine.UI.Image image;
	[SerializeField] private Sprite[] sprites;
	[SerializeField] private int currentSpriteIndex = 0;
	void Start ()  {
		image = GetComponent<UnityEngine.UI.Image>();
	}
	
	// Update is called once per frame
	void Update () {
		timeSinceLastChange += Time.deltaTime;
		if(timeSinceLastChange >= timeBetweenChanges) {
			timeSinceLastChange = 0.0f;
			currentSpriteIndex++;
			if(currentSpriteIndex >= sprites.Length) {
				currentSpriteIndex = 0;
			}
			image.sprite = sprites[currentSpriteIndex];
		}
	}
}
