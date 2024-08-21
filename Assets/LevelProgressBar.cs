using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgressBar : MonoBehaviour {
	[SerializeField] GameObject rohlicek;
	[SerializeField] float zacatekLevelu;
	[SerializeField] float konecLevelu;
	[SerializeField] Slider slider;
	void Start () {
		slider = GetComponent<Slider>();
		slider.minValue = zacatekLevelu;
		slider.maxValue = konecLevelu;
	}
	
	// Update is called once per frame
	void Update () {
		slider.value = rohlicek.transform.position.x;
	}
}
