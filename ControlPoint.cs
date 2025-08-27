using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ControlPoint : MonoBehaviour
{

    public Rigidbody ball;
    private float bMass, bDrag;
    private float xRot, yRot = 0f;
    private float shootPower = 5.5f;
    public Camera cam;
    private float camOffset = 1.75f;
    public bool isMoving = false;
    private float maxRot = 270f;
    private GameObject line;
    private ParticleSystem part;
    private GameObject point;
    private bool howToPlay = true;
    private bool playerTurn = false;
    private float maxTime = 5f;
    private float currentTime = 0f;    
    private GameObject imageX;
    public GameObject imageY;
    private Vector3 imageXPos, imageYPos, ballPos;    
    private bool rMove = true;
    private bool lMove = false;
    private bool uMove = false;
    private bool dMove = false;
    public TMP_Text textTips;
    private PointCollider pointCollider;
    public AudioClip[] audioClips;
    private AudioSource audioSource;
    

    // Start is called before the first frame update
    void Start()
    {
        line = GameObject.Find("Line");
        part = GameObject.Find("Particle System").GetComponent<ParticleSystem>();
        cam.transform.position = new Vector3(ball.transform.position.x, cam.transform.position.y, ball.transform.position.z - camOffset);
        point = GameObject.Find("PointCollider");
        imageX = GameObject.Find("ImageX");
        imageXPos = imageX.transform.position;
        imageYPos = imageY.transform.position;
        ballPos = ball.transform.position;
        bMass = ball.mass;
        bDrag = ball.drag;
        pointCollider = GameObject.Find("PointCollider").GetComponent<PointCollider>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {        
        if(howToPlay) {
            if(rMove) {
                Rotate('R');
            }
            else if(lMove) {                
                Rotate('L');
            }
            else if(dMove) {
                Rotate('D');
            }
            else if(uMove) {
                Rotate('U');
            }            
        }

        if(!isMoving && !howToPlay) {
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
                if(myTouch.phase == TouchPhase.Ended && !isMoving) {
                    audioSource.clip = audioClips[0];
                    audioSource.PlayOneShot(audioSource.clip);
                    audioSource.Play();
                    line.SetActive(false);
                    part.Play();
                    isMoving = true;
                    xRot = yRot = 0f;
                    ball.velocity = ball.transform.forward * shootPower;
                }
                if(isMoving == false) {
                    part.Stop();
                }
            }

        }
        
        cam.transform.position = new Vector3(ball.transform.position.x, cam.transform.position.y, ball.transform.position.z - camOffset);
        
        if(ball.velocity.z == 0f && isMoving) {
            line.SetActive(true);
            part.Stop();
            isMoving = false;            
            ball.transform.rotation = Quaternion.identity;
            ball.mass = bMass;
            ball.drag = bDrag;
            if((ball.transform.position.z + 0.5f) > point.transform.position.z) {
                Vector3 rot180 = ball.transform.rotation.eulerAngles;
                rot180 = new Vector3(rot180.x, rot180.y + 180, rot180.y);
                ball.transform.rotation = Quaternion.Euler(rot180);
            }
        }
        
        if(pointCollider.GetTimes() == 1 && howToPlay == true && playerTurn == false && ball.velocity.z == 0f) {
            playerTurn = true;
        }
        else if(pointCollider.GetTimes() == 2 && howToPlay == false && playerTurn == true) {            
            Invoke("LoadCourse1", 4f);
        }
    }

    private void Rotate(char direction) {
        switch(direction) {
            case 'R':
                if(currentTime < maxTime) {
                    currentTime += Time.deltaTime;
                    ball.transform.rotation = Quaternion.Euler(-yRot, currentTime * 5.5f, 0f);
                    imageX.transform.position += transform.right * currentTime/2f;
                }
                else {
                    currentTime = 0f;
                    imageX.transform.position = imageXPos;
                    rMove = false;
                    lMove = true;
                }
            break;
            case 'L':
                if(currentTime < maxTime) {
                    currentTime += Time.deltaTime;
                    ball.transform.rotation = Quaternion.Euler(-yRot, -(currentTime * 5.5f), 0f);
                    imageX.transform.position -= transform.right * currentTime/2f;
                }
                else {
                    currentTime = 0f;
                    lMove = false;
                    dMove = true;
                    Destroy(imageX);
                    ball.transform.rotation = Quaternion.identity;
                    imageY.SetActive(true);
                    textTips.text = "Deslize o dedo para baixo e para cima para escolher a altura do lançamento";
                }
            break;
            case 'D':
                if(currentTime < maxTime) {
                    currentTime += Time.deltaTime;
                    ball.transform.rotation = Quaternion.Euler(currentTime * 5.5f, xRot, 0f);
                    imageY.transform.position -= transform.up * currentTime/2f;
                }
                else {
                    currentTime = 0f;
                    imageY.transform.position = imageYPos;
                    dMove = false;
                    uMove = true;
                }
            break;
            case 'U':
                if(currentTime < maxTime) {
                    currentTime += Time.deltaTime;
                    ball.transform.rotation = Quaternion.Euler(-(currentTime * 5.5f), xRot, 0f);
                    imageY.transform.position += transform.up * currentTime/2f;
                }
                else {
                    currentTime = 0f;
                    uMove = false;
                    textTips.text = "Libere a tela quando escolher a posição para o lançamento";
                    Invoke("Release", 4f);
                }
            break;            
        }

    }

    private void Release() {
        audioSource.clip = audioClips[0];
        audioSource.PlayOneShot(audioSource.clip);
        audioSource.Play();
        Destroy(imageY);
        line.SetActive(false);
        ball.velocity = ball.transform.forward * shootPower;
        part.Play();
        Invoke("Reload", 9f);
    }

    private void Reload() {
        textTips.text = "Agora é a sua vez!";
        ball.angularVelocity = Vector3.zero;
        ball.velocity = Vector3.zero;
        ball.transform.position = ballPos;
        ball.transform.rotation = Quaternion.identity;        
        line.SetActive(true);
        line.transform.rotation = Quaternion.identity;
        ball.mass = bMass;
        ball.drag = bDrag;
        howToPlay = false;
    }

    private void LoadCourse1() {
        SceneManager.LoadScene("Course_1");
    }

}