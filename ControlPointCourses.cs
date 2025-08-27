using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class ControlPointCourses : MonoBehaviour
{

    private GameController controller;
    public Rigidbody ball;
    private Vector3 ballPos;
    private float bMass, bDrag, bAngularDrag;
    private float xRot, yRot = 0f;
    private float shootPower = 5.5f;
    public Camera cam;
    private float camOffset = 1.75f;
    public bool isMoving = false;
    public bool isSetting = true;
    private bool finished = false;
    private float maxRot = 270f;
    private GameObject line;
    private ParticleSystem part;
    private GameObject point;   
    public TMP_Text textScore;
    private PointCollider pointCollider;
    public AudioClip[] audioClips;
    private AudioSource audioSource;

    void Start()
    {
        controller = GameObject.Find("GameController").GetComponent<GameController>();
        line = GameObject.Find("Line");
        part = GameObject.Find("Particle System").GetComponent<ParticleSystem>();
        cam.transform.position = new Vector3(ball.transform.position.x, cam.transform.position.y, ball.transform.position.z - camOffset);
        point = GameObject.Find("PointCollider");        
        ballPos = ball.transform.position;
        bMass = ball.mass;
        bDrag = ball.drag;
        bAngularDrag = ball.angularDrag;
        pointCollider = GameObject.Find("PointCollider").GetComponent<PointCollider>();
        textScore.SetText("SCORE: " + PlayerPrefs.GetInt("scoreKey"));
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!isMoving && isSetting && !finished) {
            if(Input.touchCount > 0) {                
                Touch myTouch = Input.GetTouch(0);                
                if(myTouch.phase == TouchPhase.Moved) {
                    Vector2 rotation = new Vector2(myTouch.deltaPosition.x, myTouch.deltaPosition.y);
                    xRot += rotation.x/10;
                    yRot += rotation.y/10;
                    if(xRot > maxRot) {
                        xRot = maxRot;
                    }
                    if(xRot < -maxRot) {
                        xRot = -maxRot;
                    }
                    if(yRot > maxRot) {
                        yRot = maxRot;
                    }
                    if(yRot < 0f) {
                        yRot = 0f;
                    }
                    ball.transform.rotation = Quaternion.Euler(-yRot, xRot, 0f);
                }
                if(myTouch.phase == TouchPhase.Ended) {
                    audioSource.clip = audioClips[0];
                    audioSource.PlayOneShot(audioSource.clip);
                    audioSource.Play();
                    isSetting = false;
                    line.SetActive(false);
                    part.Play();
                    isMoving = true;
                    xRot = yRot = 0f;
                    ball.velocity = ball.transform.forward * shootPower;
                    int chances = controller.GetChances();
                    if(chances > 0) {
                        GameObject chance = GameObject.Find("chance" + chances.ToString());
                        var renderer = chance.GetComponent<Image>();
                        renderer.color = new Color32(255, 0, 0, 50);
                        controller.SetChances();
                    }
                }
                if(isMoving == false && ball.velocity.z == 0f && isSetting == false) {
                    part.Stop();
                    line.SetActive(true);
                    isSetting = true;
                }
                   
            }

        }
        
        cam.transform.position = new Vector3(ball.transform.position.x/2, cam.transform.position.y, ball.transform.position.z - camOffset);
        if(ball.velocity.z == 0f && isMoving) {            
            line.SetActive(true);
            part.Stop();
            isMoving = false;
            isSetting = true;
            ball.transform.rotation = Quaternion.identity;
            ball.mass = bMass;
            ball.drag = bDrag;
            ball.angularDrag = bAngularDrag;
            if((ball.transform.position.z + 0.5f) > point.transform.position.z) {
                Vector3 rot180 = ball.transform.rotation.eulerAngles;
                rot180 = new Vector3(rot180.x, rot180.y + 180, rot180.y);
                ball.transform.rotation = Quaternion.Euler(rot180);
            }
        }
        
        if(pointCollider.GetTimes() == 1 && finished == false) {
            line.SetActive(false);
            finished = true;
            int c = controller.GetChances() + 1;
            int score = c * 100;
            int totalScore = PlayerPrefs.GetInt("scoreKey");
            totalScore += score;
            PlayerPrefs.SetInt("scoreKey", totalScore);
            PlayerPrefs.Save();
            textScore.SetText("SCORE: " + PlayerPrefs.GetInt("scoreKey"));
            Invoke("LoadNextCourse", 4f);
        }
        
        if(ball.transform.position.y < -5f) {
            Reload();
        }

        if(isMoving == false && (ball.rotation.z == 0f || ball.velocity.z == 0f) && isSetting == true) {
            int numberOfChances = controller.GetChances();
            if(numberOfChances == 0 && pointCollider.GetTimes() < 1) {
                line.SetActive(false);
                ball.GetComponent<Renderer>().material.color = Color.red;                
                SceneManager.LoadScene("GameOver");
            }
        }
    }

    private void Reload() {
        ball.angularVelocity = Vector3.zero;
        ball.velocity = Vector3.zero;
        ball.transform.position = ballPos;
        ball.transform.rotation = Quaternion.identity;        
        line.SetActive(true);
        line.transform.rotation = Quaternion.identity;
        ball.mass = bMass;
        ball.drag = bDrag;
    }

    private void LoadNextCourse() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}