using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LODAdder : MonoBehaviour {
	[SerializeField] bool Old3DSOnly;
	[SerializeField] float LODDistance;
	[SerializeField] bool AddLODToThis;
	[SerializeField] float thisLODDistance;
	[SerializeField] bool thisOld3DSOnly;
	void Start() {
		bool isOld3DS = UnityEngine.N3DS.Application.isRunningAsExtApplication;
		if(Old3DSOnly && !isOld3DS) {
			return;
		}

		List<GameObject> list = new List<GameObject>();
		foreach(Transform child in transform) {
			list.Add(child.gameObject);
		}
		foreach(GameObject go in list) {
			go.AddComponent<LODGroup>();
			LOD[] lods = new LOD[1];
			Renderer[] renderers = new Renderer[1];
			renderers[0] = go.GetComponent<Renderer>();
			lods[0] = new LOD(LODDistance, renderers);
			go.GetComponent<LODGroup>().SetLODs(lods);
			go.GetComponent<LODGroup>().RecalculateBounds();
		}

		if(AddLODToThis) {
			if(thisOld3DSOnly && !isOld3DS) {
				return;
			}
			gameObject.AddComponent<LODGroup>();
			LOD[] lods = new LOD[1];
			Renderer[] renderers = new Renderer[1];
			renderers[0] = gameObject.GetComponent<Renderer>();
			lods[0] = new LOD(thisLODDistance, renderers);
			gameObject.GetComponent<LODGroup>().SetLODs(lods);
			gameObject.GetComponent<LODGroup>().RecalculateBounds();
		}
	}
}