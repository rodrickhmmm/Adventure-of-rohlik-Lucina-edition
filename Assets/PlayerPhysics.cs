using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerPhysics : MonoBehaviour {

    Rigidbody rb;
    [SerializeField] Vector3 jump;
    [SerializeField] public bool isGrounded = true;
    [SerializeField] float timeSinceJump = 0f;
    [SerializeField] float speedModifier = 1f;
    [SerializeField] float speed;
    [SerializeField] GameObject text;
    [SerializeField] float zAxis;
    [SerializeField] float minXPosition;    
    public float move;


	// Use this for initialization
	void Start() {
        rb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update() {
        if(PauseStatus.gameIsPaused) return;

		Vector2 input = new Vector2();
        bool jumpButton = false;
#if UNITY_N3DS && !UNITY_EDITOR
        UnityEngine.Debug.Log("N3DS");
        input = UnityEngine.N3DS.GamePad.CirclePad;
        jumpButton = UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.A);

#else
        input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        jumpButton = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space);
#endif

        // Debug.Log("x: " + input.x + " y: " + input.y);

        float rotationY = transform.rotation.y % 360;
        if (rotationY < 90) rotationY = 0;
        else rotationY = 180;
        transform.rotation = Quaternion.Euler(0, rotationY, 0);
        float targetModifier = isGrounded ? 1f : 0.25f;

        speedModifier = Mathf.Lerp(speedModifier, targetModifier, Time.deltaTime * 2);
        move = input.x / 10 * speedModifier * speed * Time.deltaTime;
        float x = transform.position.x + move;
        if(x < minXPosition) x = minXPosition;
		transform.position = new Vector3(x, transform.position.y, zAxis);

        if (isGrounded && jumpButton) {
            rb.AddForce(jump, ForceMode.Impulse);
            isGrounded = false;
            timeSinceJump = 0;
        }
        timeSinceJump += Time.deltaTime;

        text.GetComponent<Text>().text = input.x.ToString() + "\n" + speedModifier + "\n" + move;

        if(transform.position.y < -10) {
            Load.sceneToLoad = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(0);
		}
	}
    void OnCollisionStay() {
        if (timeSinceJump > 0.1f) {
            isGrounded = true;
        }
    }
}