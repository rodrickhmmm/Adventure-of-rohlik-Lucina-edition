using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LodEnabler : MonoBehaviour {

	// Use this for initialization
	void Start () {
		//Enable LOD Group component
		LODGroup lodGroup = GetComponent<LODGroup>();
		if(lodGroup != null) {
			lodGroup.enabled = true;
		}
	}
}
