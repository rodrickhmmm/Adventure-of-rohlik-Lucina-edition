using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowRohlik : MonoBehaviour {
	[SerializeField] GameObject rohlik;
	
	// Update is called once per frame
	void Update () {
		transform.position = new Vector3(rohlik.transform.position.x, transform.position.y, transform.position.z);
	}
}
