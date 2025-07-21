using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuTlacitko : MonoBehaviour {
    public void Click() {
        Debug.Log("Kliknuto na tlačítko");
		Load.sceneToLoad = 1;
        SceneManager.LoadScene("loadscreen");
    }
}
