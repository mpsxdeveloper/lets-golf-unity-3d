using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{

    private Rigidbody rig;

    // Start is called before the first frame update
    void Start()
    {
        rig = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnCollisionEnter(Collision other) {
        rig.mass = rig.mass + 25;
        rig.drag = rig.drag + 0.08f;
        rig.angularDrag = rig.angularDrag + 0.5f;
        if(other.gameObject.tag == "PointCollider") {
            GameObject line = GameObject.Find("Line");
            if(line != null) {                
                line.SetActive(false);   
            }
            rig.velocity = Vector3.zero;
            rig.angularVelocity = Vector3.zero;
            rig.Sleep();
        }
    }

}