using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TitleCardManager : MonoBehaviour {

	public string nazevLevelu = "UTIKANI ZE SUPERMARKETU";
	public string cisloLevelu = "1";
	public float casOdStartu = 0f;

	[SerializeField]
	Image imageCernePozadi;
	[SerializeField]
	Image imageBilePozadi;
	[SerializeField]
	Image imageRohlicky;
	[SerializeField]
	Image imageCervenyProuzek;
	[SerializeField]
	Image imageModryProuzek;
	[SerializeField]
	Image imageCernyProuzek;
	[SerializeField]
	Image imageZlutyProuzek;
	[SerializeField]
	Image imageOranzovyProuzek;
	[SerializeField]
	Text textLevel;
	[SerializeField]
	Text textNazevLevelu;
	[SerializeField]
	Text textCisloLevelu;
	[SerializeField]

	void Start () {
		Debug.Log("TitleCardManager Start() called");

		textNazevLevelu.GetComponent<UnityEngine.UI.Text>().text = nazevLevelu;
		textCisloLevelu.GetComponent<UnityEngine.UI.Text>().text = cisloLevelu;

		StartCoroutine(PlayAllAnimationsWithDelay());

		PauseStatus.PauseGame();
	}
	IEnumerator PlayAllAnimationsWithDelay() {
		yield return new WaitForSecondsRealtime(0.01f);
		PlayAllAnimations();
	}
	void PlayAllAnimations(){
		imageCernePozadi.GetComponent<Animator>().enabled = true;
		imageCernePozadi.enabled = true;
		imageBilePozadi.GetComponent<Animator>().enabled = true;
		imageBilePozadi.enabled = true;
		imageRohlicky.GetComponent<Animator>().enabled = true;
		imageRohlicky.enabled = true;
		imageCervenyProuzek.GetComponent<Animator>().enabled = true;
		imageCervenyProuzek.enabled = true;
		imageModryProuzek.GetComponent<Animator>().enabled = true;
		imageModryProuzek.enabled = true;
		imageCernyProuzek.GetComponent<Animator>().enabled = true;
		imageCernyProuzek.enabled = true;
		imageZlutyProuzek.GetComponent<Animator>().enabled = true;
		imageZlutyProuzek.enabled = true;
		imageOranzovyProuzek.GetComponent<Animator>().enabled = true;
		imageOranzovyProuzek.enabled = true;
		textLevel.GetComponent<Animator>().enabled = true;
		textLevel.enabled = true;
		textNazevLevelu.GetComponent<Animator>().enabled = true;
		textNazevLevelu.enabled = true;
		textCisloLevelu.GetComponent<Animator>().enabled = true;
		textCisloLevelu.enabled = true;

	}
	public bool alreadyResumed = false;
	void Update() {
		casOdStartu += Time.unscaledDeltaTime;

		if(casOdStartu > 4f && !alreadyResumed) {
			PauseStatus.ResumeGame();
			alreadyResumed = true;
		}
		if(casOdStartu > 4.5f) {
			Debug.Log("Destroying TitleCardManager after 4 seconds");
			Destroy(gameObject);
		}
	}
}
