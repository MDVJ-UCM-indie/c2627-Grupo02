using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public struct Floor
{
    public string name;
    public List<Room> rooms;
    public float height;
}

[Serializable]
public struct FloorInstance
{
    public List<Room> rooms;
}

public class Building : MonoBehaviour
{
    [SerializeField]
    private List<Floor> floors;

    private Graph roomGraph;

    [SerializeField, HideInInspector]
    private List<FloorInstance> built = new List<FloorInstance>();
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateGraph();        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [ContextMenu("Rebuild")]
    void Rebuild()
    {
        built.Clear();
        for (int k = transform.childCount - 1; k >= 0; k--)
            DestroyImmediate(transform.GetChild(k).gameObject);
        
        float currentHeight = 0f;
        for (int i = 0; i < floors.Count;i++)
        {
            Floor currentFloor = floors[i];
            float currentLength = 0f;
            FloorInstance floorInstance = new FloorInstance{ rooms = new List<Room>() };
            built.Add(floorInstance);
            
            for (int j = 0; j < currentFloor.rooms.Count;j++)
            {
                Room currentRoom = currentFloor.rooms[j];
                #if UNITY_EDITOR
                    Room instance = (Room)UnityEditor.PrefabUtility.InstantiatePrefab(currentRoom, transform);
                #else
                    Room instance = Instantiate(currentRoom, transform);
                #endif
                currentLength += currentRoom.Width / 2f;
                //Debug.Log($"{currentRoom.name}: width = {currentRoom.Width}");
                instance.transform.localPosition = new Vector3(currentLength, currentHeight, 0f);
                //instanciar habitacion teniendo en cuenta todos los offsets
                currentLength += currentRoom.Width/2f;
                floorInstance.rooms.Add(instance);
            }

            currentHeight += currentFloor.height;
        }
        #if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }


    void CreateGraph()
    {
        roomGraph = new Graph();
        for (int i = 0; i < built.Count; i++)
        {
            for (int j = 0; j < built[i].rooms.Count; j++)
            {
                Room currentRoom = built[i].rooms[j];
                Node roomNode = new Node();
                roomNode.room = currentRoom;
                roomNode.exits = new HashSet<Vertex>();
                //check only left and down
                if (j>0&&(currentRoom.Exits.left != null || built[i].rooms[j - 1].Exits.right != null))//si no es la primera habitación y la anterior tiene salida a la derecha
                {
                    Room previous = built[i].rooms[j - 1];
                    //el interactuable nexo puede estar en esta habitacion o en la anterior
                    Interactable through =
                        (previous.Exits.right != null ? previous.Exits.right : currentRoom.Exits.left);
                    
                    roomGraph.Connect(roomNode, roomGraph.getRoomNode(previous), through, through);
                    
                }
                roomGraph.AddNode(roomNode);
            }
        }
    }
    
    void OnDrawGizmos()
    {
        if (roomGraph == null) return;

        foreach (Node node in roomGraph.Nodes)
        {
            Vector3 from = node.room.transform.position;
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(from, 0.2f);

            foreach (Vertex edge in node.exits)
            {
                Gizmos.color = edge.through != null ? Color.yellow : Color.green;
                Gizmos.DrawLine(from, edge.to.room.transform.position);
            }
        }
    }
}
