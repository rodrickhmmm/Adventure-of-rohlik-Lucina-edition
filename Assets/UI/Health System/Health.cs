using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour {

    public float health;
    private float healthLastFrame = -1;
    
    public int numOfHearts;

    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    int frame = 0;
    int updateEvery = 10;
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
