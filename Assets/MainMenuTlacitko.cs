using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuTlacitko : MonoBehaviour {
    public void Click() {
        Load.sceneToLoad = 1;
        SceneManager.LoadScene("loadscreen");
    }
}
