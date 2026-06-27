using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class TrebuchetController : MonoBehaviour
{

    public Rigidbody weight;
    public GameObject projectitle;
    public GameObject prebProj;
    public Transform parProj;


    public Transform secondArmTransform;

    public Animator animator1;
    public Animator animator2;
    public Animator animator3;
    public Animator animator4;

    public Parameters parameters;

    // Start is called before the first frame update
    void Start()
    {

    }

    public float angle = -1f;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            projectitle = Instantiate(prebProj);
            projectitle.transform.parent = parProj;
            projectitle.transform.localPosition = Vector3.zero;
            projectitle.transform.localScale = Vector3.one;
        }

        if (parameters.input.move != Vector2.zero)
        {
            transform.rotation *= Quaternion.Euler(0f, parameters.input.move.x, 0f);
        }


        if (Input.GetKeyDown(KeyCode.F))
        {
            //weight.isKinematic = false;
            animator1.SetBool("shoot", true);
            animator2.SetBool("shoot", true);
            animator3.SetBool("shoot", true);
            animator4.SetBool("shoot", true);
        }
        /*
                if (secondArmTransform.localPosition.z > angle){
                    HingeJoint hingeJoint;
                    hingeJoint = projectitle.GetComponent<HingeJoint>();
                    Destroy(hingeJoint);
                }
             */
    }
    public float power;
    void Fly()
    {
        projectitle.GetComponent<Rigidbody>().isKinematic = false;

        projectitle.GetComponent<Rigidbody>().AddForce(-projectitle.transform.parent.up * power);

        projectitle.transform.parent = null;
        //UnityEditor.EditorApplication.isPaused = true;
    }

    void returnFromFly()
    {
            animator1.SetBool("shoot", false);
            animator2.SetBool("shoot", false);
            animator3.SetBool("shoot", false);
            animator4.SetBool("shoot", false);
    }
}
