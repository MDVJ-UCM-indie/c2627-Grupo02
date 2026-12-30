using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class Exits
{
    public Interactable up;
    public Interactable down;
    public Interactable left;
    public Interactable right;
}


[ExecuteAlways]     //para que se ejecute tanto en modo editar como modo juego
public class Room : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Vector2 size = new Vector2(7f, 3f);

    [SerializeField] private Exits exits;
    public Exits Exits=> exits;
    

    public float Width => size.x;
    public float Height => size.y;

    private HashSet<Interactable> objectsInRoom = new HashSet<Interactable>();

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Interactable obj = other.gameObject.GetComponent<Interactable>();

        if (obj!=null)
        {
            objectsInRoom.Add(obj);
        }
        Debug.Log($"{objectsInRoom.Count}: {string.Join(", ", objectsInRoom)}");
    }

    private void OnTriggerExit(Collider other)
    {
        Interactable obj = other.gameObject.GetComponent<Interactable>();

        if (obj!=null)
        {
            objectsInRoom.Remove(obj);
        }
        Debug.Log($"{objectsInRoom.Count}: {string.Join(", ", objectsInRoom)}");
    }

    public bool Contains(Interactable obj)
    {
        return objectsInRoom.Contains(obj);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(new Vector2(0,0), new Vector3(Width,Height, 3));
    }
}
