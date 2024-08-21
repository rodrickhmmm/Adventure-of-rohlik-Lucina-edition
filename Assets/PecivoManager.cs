using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PecivoManager : MonoBehaviour {
	//how many rohliks from how many should be hidden (fraction, eg 2/3)
	[SerializeField] int kolikrohliku;
	[SerializeField] int zkolika;
	[SerializeField] GameObject text;
	[SerializeField] bool addLOD;
	[SerializeField] float distanceLOD;
	[SerializeField] bool debugSimulateOld3DS;

	void Start () {
		if(UnityEngine.N3DS.Application.isRunningAsExtApplication == false || debugSimulateOld3DS) {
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

			if(addLOD) {
				foreach(GameObject go in list) {
					if(go != null) {
						go.AddComponent<LODGroup>();
						// Add LOD level that will show the curent object and hide it when camera is further than 10 units
						LOD[] lods = new LOD[1];
						Renderer[] renderers = new Renderer[1];
						renderers[0] = go.GetComponent<Renderer>();
						lods[0] = new LOD(distanceLOD, renderers);
						go.GetComponent<LODGroup>().SetLODs(lods);
						go.GetComponent<LODGroup>().RecalculateBounds();

					}
				}
			}
		}
		else if(text != null) {
			text.GetComponent<Text>().text = "New 3DS";
		}
	}
}
