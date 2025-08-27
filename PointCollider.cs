using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointCollider : MonoBehaviour
{

    private Rigidbody rig;
    private int times = 0;
    private GameObject line;

    void OnCollisionEnter(Collision other) {        
        if(other.gameObject.tag == "Ball") {            
            rig = GameObject.Find("GolfBall").GetComponent<Rigidbody>();
            rig.mass = rig.mass + 500;
            rig.drag = rig.drag + 70f;
            rig.angularDrag = rig.angularDrag + 0.5f;
            line = GameObject.Find("Line");
            if(line != null) {
                line.SetActive(false);
            }
            if(times == 0) {
                times = 1;
                return;
            }
            if(times == 1) {
                times = 2;
                return;
            }
        }
    }

    public int GetTimes() {
        return times;
    }

}