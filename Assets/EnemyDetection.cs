using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour {
    void OnTriggerEnter (Collider collision){
        Debug.Log("coca cola espuma" + collision.gameObject.layer);

    }
}
