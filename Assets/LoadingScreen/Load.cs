using UnityEngine;
using UnityEngine.SceneManagement;

public class Load : MonoBehaviour {
	public UnityEngine.UI.Text progressTextMesh;
	public static int sceneToLoad = 1; // Change this to the name of your scene

	private AsyncOperation loadingOperation;
	public UnityEngine.UI.Slider slider;
	private void Start() {
		Application.backgroundLoadingPriority = ThreadPriority.Low;
		progressTextMesh = GetComponent<UnityEngine.UI.Text>();
		StartCoroutine(LoadSceneAsync());
	}
	bool loading = false;
	private System.Collections.IEnumerator LoadSceneAsync() {
		if(loading == false) {
			loadingOperation = SceneManager.LoadSceneAsync(sceneToLoad);
			loadingOperation.allowSceneActivation = false;
			loading = true;
		}
		while(!loadingOperation.isDone) {
			float progress = loadingOperation.progress; // The operation.progress goes up to 0.9
			progressTextMesh.text = "Načteno rohlíků:" + progress*100 + "%" + "\n Prosím vyčkej...";
			slider.value = progress;
			Debug.Log(progress);
			if(progress >= 0.9f) {
				loadingOperation.allowSceneActivation = true;
			}
			yield return null;
		}
	}
}