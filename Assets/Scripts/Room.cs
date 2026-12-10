using System;
using Unity.VisualScripting;
using UnityEngine;

[ExecuteAlways]     //para que se ejecute tanto en modo editar como modo juego
public class Room : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Vector2 size = new Vector2(7f, 3f);

    public float Width => size.x;
    public float Height => size.y;
    // private void OnValidate()
    // {
    //     roomWidth = GetComponent<Collider>().bounds.size.x;
    //     roomHeight = GetComponent<Collider>().bounds.size.y;
    // }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(new Vector2(0,0), new Vector3(Width,Height, 3));
    }
}
