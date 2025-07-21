using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseStatus : MonoBehaviour {
	public static bool gameIsPaused = false;

	private static Text text;
	[SerializeField] Text _text; // Reference to the pause button

	public void Start() {

		Debug.Log("PauseStatus Start() called");
		text = _text;
	}

	public void TogglePause() {
		if (gameIsPaused) {
			ResumeGame();
		} else {
			PauseGame();
		}
	}

	public static void PauseGame() {
		gameIsPaused = true;
		Time.timeScale = 0f; // Stop the game time
		text.text = "Resume";
	}

	public static void ResumeGame() {
		gameIsPaused = false;
		Time.timeScale = 1f; // Resume the game time
		text.text = "Pause";
	}
}
