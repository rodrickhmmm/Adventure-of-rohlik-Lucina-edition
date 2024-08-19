using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PecivoManager : MonoBehaviour {
	//how many rohliks from how many should be hidden (fraction, eg 2/3)
	[SerializeField] int kolikrohliku;
	[SerializeField] int zkolika;
	[SerializeField] GameObject text;

	void Start () {
		if(UnityEngine.N3DS.Application.isRunningAsExtApplication == false) {
			if(text != null) {
				text.GetComponent<Text>().text = "Old 3DS";
			}
			List<GameObject> list = new List<GameObject>();
			foreach(Transform child in transform) {
				list.Add(child.gameObject);
			}

			int i = 0;
			foreach(GameObject go in list) {
				if(i % zkolika < kolikrohliku) {
					//go.SetActive(false);
					Destroy(go);
				}
				i++;
			}
		}
		else if(text != null) {
			text.GetComponent<Text>().text = "New 3DS";
		}
	}
}
