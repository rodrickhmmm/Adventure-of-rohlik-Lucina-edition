using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour {
    [SerializeField] Health health;
    void Start() {
		health = GetComponent<Health>();
	}
	void OnTriggerEnter (Collider collision){
        Debug.Log("coca cola espuma" + collision.gameObject.layer);
        Item item = collision.gameObject.GetComponent<Item>();
		if(item != null) {
            health.health += item.addHPs;
			if(item.destroyOnPickup) {
				Destroy(collision.gameObject);
			}
		}

    }
}
