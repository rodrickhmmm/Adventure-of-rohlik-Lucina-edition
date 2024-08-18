using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteManager : MonoBehaviour {
	[SerializeField] PlayerPhysics pp;
	[SerializeField] Texture normalTexture;
	[SerializeField] Texture jumpTexture;
	[SerializeField] Material rohlikMaterial;
	int lastTexture = 0;
	int lastMirrorState = 0;
	void Start() {
		pp = GetComponent<PlayerPhysics>();
		rohlikMaterial = GetComponent<Renderer>().material;
	}

	// Update is called once per frame
	void Update () {
		//nastavi jump texturu pokud rohlik jumpuje jak svarta a předchozi frame ještě nejumpoval
		if(pp.isGrounded) {
			if(lastTexture != 0) {
				rohlikMaterial.mainTexture = normalTexture;
				lastTexture = 0;
			}
		}
		else {
			if(lastTexture != 1) {
				rohlikMaterial.mainTexture = jumpTexture;
				lastTexture = 1;
			}
		}

		//nastavi mirror textury pokud rohlik jede opacnym smerem nez predchozi frame
		if(pp.move < 0) {
			if(lastMirrorState != 1) {
				rohlikMaterial.mainTextureScale = new Vector2(-1, 1);
				lastMirrorState = 1;
			}
		}
		else if(pp.move > 0) {
			if(lastMirrorState != 0) {
				rohlikMaterial.mainTextureScale = new Vector2(1, 1);
				lastMirrorState = 0;
			}
		}

	}
}
