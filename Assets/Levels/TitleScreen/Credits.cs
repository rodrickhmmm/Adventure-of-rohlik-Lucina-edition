using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Credits : MonoBehaviour {
	[SerializeField] GameObject TextManager;
	[SerializeField] List<GameObject> logosToHide;
	bool active = false;
	[SerializeField] bool bottomScreen;
	public void StartCredits() {
		Debug.Log("starting credits: " + this.gameObject.name);
		active = true;

		if(!bottomScreen) {
			GetComponent<RectTransform>().position = new Vector3(GetComponent<RectTransform>().position.x, -590 + 200, GetComponent<RectTransform>().position.z);
			TextManager.SetActive(false);
			foreach(GameObject logo in logosToHide) {
				logo.SetActive(false);
			}
			Debug.LogWarning("TextManager.active = false");
		}
		else {
			GetComponent<RectTransform>().position = new Vector3(GetComponent<RectTransform>().position.x, -320 + 200, GetComponent<RectTransform>().position.z);
		}
	}
	void endCredits() {
		active = false;
		if(!bottomScreen) {
			TextManager.active = true;
			foreach(GameObject logo in logosToHide) {
				logo.active = true;
			}
			GetComponent<RectTransform>().position = new Vector3(GetComponent<RectTransform>().position.x, -590, GetComponent<RectTransform>().position.z);
		}
		else {
			GetComponent<RectTransform>().position = new Vector3(GetComponent<RectTransform>().position.x, -320, GetComponent<RectTransform>().position.z);
		}

	}
	void Update() {
		if(active) {
			//Debug.Log("Scrolling credits");
			GetComponent<RectTransform>().position = new Vector3(GetComponent<RectTransform>().position.x, GetComponent<RectTransform>().position.y + Time.deltaTime * 100, GetComponent<RectTransform>().position.z);
			bool end = false;
#if UNITY_N3DS && !UNITY_EDITOR
        UnityEngine.Debug.Log("N3DS");
        end = UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.A);

#else
			end = Input.GetKeyDown(KeyCode.Space);
			if(end) Debug.Log("ENTER PRESSED");
#endif
			if(end) {
				Debug.Log("skipping creditsa");
				endCredits();
			}

			if(GetComponent<RectTransform>().position.y > 520 + 200) {
				Debug.Log("ending credits, end reached");
				endCredits();
			}
		}

	}
}
