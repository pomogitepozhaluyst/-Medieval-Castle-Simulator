using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestructableObjectController : MonoBehaviour
{
    public GameObject[] roots = new GameObject[4];
    [HideInInspector] public DestroyedPieceController[] root_dest_pieces = new DestroyedPieceController[4];

    private List<DestroyedPieceController> destroyed_pieces = new List<DestroyedPieceController>();

    public  List<GameObject> group1;
    List<GameObject> group2;
    List<GameObject> group3;
    List<GameObject> group4;


    public BoxCollider collider1;

    private void Awake()
    {
        for (int i = 0; i <transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            var _dpc = child.gameObject.AddComponent<DestroyedPieceController>();

            var _mc = child.gameObject.AddComponent<MeshCollider>();
            _mc.convex = true;
            destroyed_pieces.Add(_dpc);
        }

        for (int _i = 0; _i < 4; _i++)
        {
            root_dest_pieces[_i] = roots[_i].GetComponent<DestroyedPieceController>();
        }
    }


    public float timeToFly;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 11)
        {


        
          for (int i = 0; i < group1.Count; i++)
        {
            var _rigidbody = group1[i].AddComponent<Rigidbody>();
            _rigidbody.isKinematic = false;
                _rigidbody.useGravity = false;
                timeToFly = 0.2f;
                isAttacked = true;
            _rigidbody.mass = 5;
        }

        }
    }

    bool isAttacked;
    private void Update()
    {
        if (timeToFly > 0f && isAttacked)
        {
            timeToFly -= Time.deltaTime;
        }
        else if (timeToFly <= 0f && isAttacked)
        {
            timeToFly = 0f;
            for (int i = 0; i < group1.Count; i++)
            {
                var child = group1[i];
                var _rigidbody = group1[i].GetComponent<Rigidbody>();
                _rigidbody.useGravity = true;
            }
            isAttacked = false;
        }






    }

}