using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour {
	[SerializeField] int textX;
	[SerializeField] int textY;
	[SerializeField] int lineHeight;
	[SerializeField] int fontSize;
	[SerializeField] Font font;
	[SerializeField] Material fontMaterial;
	[SerializeField] Font boldFont;
	[SerializeField] Material boldFontMaterial;
	[SerializeField] Color textColor;
	[SerializeField] Color selectedTextColor;
	[SerializeField] TextAnchor alignment;
	[SerializeField] GameObject textPrefab;
	[SerializeField] Vector2 shadowOffset;
	[SerializeField] Color shadowColor;

	[SerializeField] List<string> menuNames = new List<string>();
	Credits credits;
	Credits credits2;

    void Start() {
        textMaterial = new Material(fontMaterial);
        textMaterial.color = textColor;
        shadowTextMaterial = new Material(fontMaterial);
        shadowTextMaterial.color = shadowColor;
        selectedTextBoldMaterial = new Material(boldFontMaterial);
        selectedTextBoldMaterial.color = selectedTextColor;
        boldShadowTextMaterial = new Material(boldFontMaterial);
        boldShadowTextMaterial.color = shadowColor;


        credits = GameObject.Find("Creditas").GetComponent<Credits>();
        credits2 = GameObject.Find("Creditas2").GetComponent<Credits>();
        for (int i = 0; i < menuNames.Count; i++) {
            GameObject shad = Instantiate(textPrefab);

            shad.name = i.ToString() + "shadow";
            shad.transform.parent = this.transform;

            shad.GetComponent<Text>().text = menuNames[i];
            shad.GetComponent<Text>().font = font;
            shad.GetComponent<Text>().material = shadowTextMaterial;
            shad.GetComponent<Text>().fontSize = fontSize;
            shad.GetComponent<Text>().alignment = alignment;


            int textY_ = textY + (i * lineHeight);
            Debug.Log("textY_ = " + textY_ + ", textY: " + textY + ", i: " + i);
            shad.GetComponent<RectTransform>().anchorMin = new Vector2(0, 1);
            shad.GetComponent<RectTransform>().anchorMax = new Vector2(0, 1);
            shad.GetComponent<RectTransform>().pivot = new Vector2(0, 1);
            shad.GetComponent<RectTransform>().position = new Vector3(textX, 240 - textY_, 0);

            GameObject text = Instantiate(shad);
            text.transform.parent = shad.transform;

            text.GetComponent<Text>().material = textMaterial;

            text.GetComponent<RectTransform>().position = new Vector3(textX + shadowOffset.x, 240 - textY_ + shadowOffset.y, 0);
            texts.Add(text.GetComponent<Text>());
        }

    }

    List<Text> texts = new List<Text>();
    int selected = 0;

    Material textMaterial;
    Material shadowTextMaterial;
    Material selectedTextBoldMaterial;
    Material boldShadowTextMaterial;

    void Update() {
        int input = 0;
        bool confirm = false;
#if UNITY_N3DS && !UNITY_EDITOR
		UnityEngine.Debug.Log("N3DS");
		if(UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.Up)) {
			input = -1;
		}
		else if(UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.Down)) {
			input = 1;
		}
		if(UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.A)) {
			confirm = true;
		}
#else
        if (Input.GetKeyDown(KeyCode.DownArrow)) {
            input = 1;
        }
        if (Input.GetKeyDown(KeyCode.UpArrow)) {
            input = -1;
        }
        if (Input.GetKeyDown(KeyCode.Return)) {
            confirm = true;
        }
#endif

        if (input == 1) {
            selected++;
            if (selected >= menuNames.Count) {
                selected = 0;
            }
        }
        if (input == -1) {
            selected--;
            if (selected < 0) {
                selected = menuNames.Count - 1;
            }
        }

        for (int i = 0; i < menuNames.Count; i++) {
            if (i == selected) {
                texts[i].material = selectedTextBoldMaterial;
                texts[i].font = boldFont;

                texts[i].gameObject.transform.parent.GetComponent<Text>().material = boldShadowTextMaterial;
                texts[i].gameObject.transform.parent.GetComponent<Text>().font = boldFont;

            }
            else {
                texts[i].material = textMaterial;
                texts[i].font = font;

                texts[i].gameObject.transform.parent.GetComponent<Text>().material = shadowTextMaterial;
                texts[i].gameObject.transform.parent.GetComponent<Text>().font = font;
            }
        }

        if (confirm) {
            ProcessClick(selected);
        }

    }
    void ProcessClick(int selectedMenu) {
		switch(selectedMenu) {
			case 0:
				Debug.Log("Spustit hru");
                //SceneManager.LoadScene(1);
                GameObject.Find("Audio Source").GetComponent<AudioSource>().Stop();
                Load.sceneToLoad = 2;
				SceneManager.LoadScene("loadscreen");
				break;
			case 1:
                GameObject.Find("Audio Source").GetComponent<AudioSource>().Stop();
                Load.sceneToLoad = 3;
                SceneManager.LoadScene("loadscreen");
                break;
			case 2:
				Debug.Log("Nastav");
				break;
			case 3:
				Debug.Log("Creds");
				credits.StartCredits();
				credits2.StartCredits();
				break;
			case 4:
				Debug.Log("Zavrit");
                Application.Quit();
                break;
		}
	}
}