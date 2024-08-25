using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMoveToPlayer : MonoBehaviour {

	[SerializeField] Camera camera;

	Material material; 
	void Start () {
		material = GetComponent<Renderer>().material;
	}

	void Update () {
		//check if this object is visible by the camera
		Vector3 screenPoint = camera.WorldToViewportPoint(transform.position);
		bool onScreen = screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;

		if(onScreen) {
			//get the player position
			Vector3 playerPos = GameObject.Find("Player").transform.position;
			//move towards the player
			Vector3 babkaVector = Vector3.MoveTowards(transform.position, playerPos, 0.06f);
			babkaVector.y = transform.position.y;
			transform.position = babkaVector;

			bool direction = playerPos.x > transform.position.x;
			//set the material scale based on the direction
			material.mainTextureScale = new Vector2(direction ? -1 : 1, 1);
		}
	}
}
