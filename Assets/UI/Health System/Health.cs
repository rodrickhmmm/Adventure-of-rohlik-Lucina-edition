using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour {

    [SerializeField] List<GameObject> GameOverScreen;
    [SerializeField] int Duration;


    public float health;
    private float healthLastFrame = -1;
    
    public int numOfHearts;

    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    int frame = 0;
    int updateEvery = 10;

    void Start() {
        foreach (var gameObject in GameOverScreen) {
            gameObject.SetActive(false);
        }
    }
    void Update() {
        frame++;
        if(frame != updateEvery) {
            return;
        }
        frame = 0;

        if (health != healthLastFrame) {
            healthLastFrame = health;
            UpdateHearts();
        }

        if (health == 0) {
            StartCoroutine(GameOver());
        }
    }

    IEnumerator GameOver() {
        GameObject.Find("Audio Source").GetComponent<AudioSource>().Stop();
        foreach (var gameObject in GameOverScreen) {
        gameObject.SetActive(true);
    }
        yield return new WaitForSeconds(Duration);
        Load.sceneToLoad = 1;
        SceneManager.LoadScene("loadscreen");
    }

    void UpdateHearts(){
        if (health > numOfHearts) { 
            health = numOfHearts;
        }

        for (int i = 0; i < hearts.Length; i++) {

            if (i < health) {
                hearts[i].sprite = fullHeart;
            } else {
                hearts[i].sprite = emptyHeart;
            }

            if (i < numOfHearts) {
                hearts[i].enabled = true;
            }
            else {
                hearts[i].enabled = false;
            }
            } 
        }
    }
