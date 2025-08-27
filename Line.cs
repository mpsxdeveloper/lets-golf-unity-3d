using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{

    private bool moveRight = true;
    private float rotationSpeed = 5f;
    private float x = 0f;
    private float maxRot = 2.7f;

    // Start is called before the first frame update
    void Start()
    {        
    }

    private void MoveLine() {        
        
        if(moveRight) {
            x += rotationSpeed; 
            transform.rotation = Quaternion.Euler(0f, x, 0f);
        }
        else {
            x -= rotationSpeed;
            transform.rotation = Quaternion.Euler(0f, x, 0f);
        }        
        
        if(transform.rotation.y > maxRot) {
            moveRight = false;            
        }
        if(transform.rotation.y < -maxRot) {
            moveRight = true;
        }
    }

}