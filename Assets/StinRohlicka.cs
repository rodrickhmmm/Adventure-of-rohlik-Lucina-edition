using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StinRohlicka : MonoBehaviour {
	[SerializeField] GameObject stin;
	[SerializeField] float xOffsetWithHeight;
	[SerializeField] float zOffsetWithHeight;
	[SerializeField] float scaleWithHeight;
	[SerializeField] float distance;
	[SerializeField] float from1;
	[SerializeField] float from2;
	[SerializeField] float to1;
	[SerializeField] float to2;
	[SerializeField] float adjustedDistance;
	PlayerPhysics pp;
	int xMirror = 1;
	void Start() {
		pp = GetComponent<PlayerPhysics>();
	}

	void Update () {
		if(pp.move > 0.01f) {
			xMirror = 1;
		}
		else if(pp.move < -0.01f) {
			xMirror = -1;
		}
		//raycast to the ground
		RaycastHit hit;
		if(Physics.Raycast(transform.position, Vector3.down, out hit)) {
			distance = Vector3.Distance(transform.position, hit.point) - 0.3749f;
			//Debug.Log("distance: " + distance);
			//set the position of the shadow
			stin.transform.position = hit.point + new Vector3(xOffsetWithHeight * distance, 0.1f, zOffsetWithHeight * distance);
			//set the scale of the shadow

			adjustedDistance = map(distance, from1, from2, to1, to2);
			float adjustedScale = scaleWithHeight * adjustedDistance;
			stin.transform.localScale = new Vector3(adjustedScale * xMirror, 1, adjustedScale);
		}
	}
	float map(float value, float start1, float stop1, float start2, float stop2) {
		float outgoing = start2 + (stop2 - start2) * ((value - start1) / (stop1 - start1));
		return outgoing;
	}
}

