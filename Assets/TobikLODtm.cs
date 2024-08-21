using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TobikLODtm : MonoBehaviour {
	[SerializeField] bool hideChild;
	[SerializeField] float childHideDistance;
	[SerializeField] bool childHideApprox;
	List<GameObject> child;
	[SerializeField] bool hideThis;
	[SerializeField] float thisHideDistance;
	[SerializeField] float currentDistance;
	[SerializeField] int frame = 0;
	[SerializeField] int checkevery = 0;

	void Start () {
#if !UNITY_N3DS
		checkevery = UnityEngine.N3DS.Application.isRunningAsExtApplication ? 5 : 15;
#else
		checkevery = 5;
#endif
		if(hideChild) {
			child = new List<GameObject>();
			foreach(Transform t in transform) {
				child.Add(t.gameObject);
			}
		}
	}
	
	// Update is called once per frame
	void Update () {
		frame++;
		if(frame >= checkevery) {
			frame = 0;
		}
		else {
			return;
		}

		currentDistance = Vector3.Distance(transform.position, Camera.main.transform.position);

		if(hideChild) {
			if(childHideApprox) {
				if(currentDistance > childHideDistance) {
					foreach(GameObject g in child) {
						g.SetActive(false);
					}
				}
				else {
					foreach(GameObject g in child) {
						g.SetActive(true);
					}
				}
			}
			else {
				foreach(GameObject g in child) {
					if(Vector3.Distance(g.transform.position, Camera.main.transform.position) > childHideDistance) {
						g.SetActive(false);
					}
					else {
						g.SetActive(true);
					}
				}
			}
		}
		if(hideThis) {
			currentDistance = Vector3.Distance(transform.position, Camera.main.transform.position);
			if(currentDistance > thisHideDistance) {
				gameObject.GetComponent<MeshRenderer>().enabled = false;
			}
			else {
				gameObject.GetComponent<MeshRenderer>().enabled = true;
			}
		}
	}
}
