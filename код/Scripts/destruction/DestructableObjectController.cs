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
           // var _rigidbody = child.gameObject.AddComponent<Rigidbody>();
            /*_rigidbody.isKinematic = false;
            _rigidbody.useGravity = false;
            _rigidbody.mass = 80;*/
            var _mc = child.gameObject.AddComponent<MeshCollider>();
            _mc.convex = true;
            destroyed_pieces.Add(_dpc);
        }

        for (int _i = 0; _i < 4; _i++)
        {
            root_dest_pieces[_i] = roots[_i].GetComponent<DestroyedPieceController>();
        }
        //StartCoroutine(run_physics_steps(10));
    }


    public float timeToFly;

    void OnTriggerEnter(Collider other)
    {
        // Check if the entering GameObject's layer is included in the targetLayer mask
        if (other.gameObject.layer == 11)
        {


        
          for (int i = 0; i < group1.Count; i++)
        {
//            var _dpc = child.gameObject.AddComponent<DestroyedPieceController>();
            var _rigidbody = group1[i].AddComponent<Rigidbody>();
            _rigidbody.isKinematic = false;
                _rigidbody.useGravity = false;
                timeToFly = 0.2f;
                isAttacked = true;
            _rigidbody.mass = 5;
        }
            //Debug.Log("Triggered by an object on the target layer!");
            // Add your desired trigger logic here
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
                var child = group1[i];//transform.GetChild(i);
                var _rigidbody = group1[i].GetComponent<Rigidbody>();
                _rigidbody.useGravity = true;
            }
            isAttacked = false;
        }


        /*   if (DestroyedPieceController.is_dirty)
           {

               foreach (var destroyed_piece in destroyed_pieces)
               {
                   destroyed_piece.visited = false;
               }


               // do a breadth first search to find all connected pieces
               for (int _i = 0; _i < 4; _i++)
                   find_all_connected_pieces(root_dest_pieces[_i]);

               // drop all pieces not reachable from root
               foreach (var piece in destroyed_pieces)
               {
                   if (piece && !piece.visited)
                   {
                       piece.drop();
                   }
               }
           }*/




    }
/*
    private void find_all_connected_pieces(DestroyedPieceController destroyed_piece)
    {
        if (!destroyed_piece.visited)
        {
            if (!destroyed_piece.is_connected)
                return;
            destroyed_piece.visited = true;

            foreach (var _pdc in destroyed_piece.connected_to)
            {
                find_all_connected_pieces(_pdc);
            }
        }
        else
            return;
    }

    private IEnumerator run_physics_steps(int step_count)
    {
        for (int i = 0; i < step_count; i++)
            yield return new WaitForFixedUpdate();
        
        foreach( var piece in destroyed_pieces)
        {
            piece.make_static();
        }
    }*/
}