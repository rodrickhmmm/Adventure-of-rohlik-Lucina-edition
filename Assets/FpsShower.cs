using System.Collections.Generic;
using UnityEngine;

public class FpsShower : MonoBehaviour {

    [SerializeField] List<GameObject> gameObjects;

    // Use this for initialization
    void Start() {
        foreach (var gameObject in gameObjects) {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update() {
        bool press;
#if UNITY_N3DS && !UNITY_EDITOR
        press = UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.X) || UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.Y);
#else
        press = Input.GetKeyDown(KeyCode.Backspace);
#endif
        if (press) {
            foreach (var gameObject in gameObjects) {
                gameObject.SetActive(!gameObject.activeSelf);
            }
        }
    }
}