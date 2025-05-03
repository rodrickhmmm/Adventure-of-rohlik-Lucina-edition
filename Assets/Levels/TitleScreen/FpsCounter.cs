using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.N3DS;
public class FpsCounter : MonoBehaviour {
	// Update is called once per frame
	UnityEngine.UI.Text text = null;
	NumberFormatInfo nfi;
	void Start() {
		text = GetComponent<UnityEngine.UI.Text>();

		nfi = new NumberFormatInfo {
			NumberDecimalSeparator = ",",
			NumberGroupSeparator = " ",
			NumberGroupSizes = new[] { 3 }
		};
	}
	const int fps_history_length = 30;
	int[] fps_history = new int[fps_history_length];
	int fps_history_index = 0;


	float lastUpdate = 0;
	void Update () {
		lastUpdate += Time.deltaTime;
		float fps = 1.0f / Time.deltaTime;
		fps_history[fps_history_index] = (int)(fps + 0.5f);
		fps_history_index = (fps_history_index + 1) % fps_history_length;
		int sum = 0;
		for(int i = 0; i < fps_history_length; i++) {
			sum += fps_history[i];
		}
		int smooth_fps = sum / fps_history_length;


		if (lastUpdate < 1) return;
		lastUpdate = 0;

		//check if running on Windows in editor or not
#if UNITY_EDITOR
		string text =
	"FPS: " + fps + "\n" +
	"Smooth fps: " + smooth_fps + "\n";
#else
		string text =
			"FPS: " + fps + "\n" +
			"Smooth fps: " + smooth_fps + "\n" +
			"mem size: " + SystemInfo.systemMemorySize + "MB" + "\n" +
			"Free Dev: " + ((float)UnityEngine.N3DS.Debug.GetDeviceFree() / 1024).ToString("N", nfi) + "KiB \n" +
			"Free Sys: " + ((float)UnityEngine.N3DS.Debug.GetSystemFree() / 1024).ToString("N", nfi) + "KiB \n" +
			"Free VRAM A: " + ((float)UnityEngine.N3DS.Debug.GetVRAMAFree() / 1024).ToString("N", nfi) + "KiB \n" +
			"Free VRAM A: " + ((float)UnityEngine.N3DS.Debug.GetVRAMBFree() / 1024).ToString("N", nfi) + "KiB";
#endif
		this.text.text = text;
	}
}
