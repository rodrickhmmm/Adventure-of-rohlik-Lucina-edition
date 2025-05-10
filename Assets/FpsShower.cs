using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FpsShower : MonoBehaviour {

    [SerializeField] List<GameObject> gameObjects;
    public UnityEngine.UI.Text ChangingText;

    // Use this for initialization
    void Start() {
        ChangingText.text = "Debug Nezobrazen";
        foreach (var gameObject in gameObjects) {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update() {
        bool press;
#if UNITY_N3DS && !UNITY_EDITOR
		press = UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.X);
#else
        press = Input.GetKeyDown(KeyCode.Backspace);
# endif
        if (press == true) {
            foreach (var gameObject in gameObjects) {
                gameObject.SetActive(!gameObject.activeSelf);
                ChangingText.text = "Debug Zobrazen";
            }
        }
    }

}