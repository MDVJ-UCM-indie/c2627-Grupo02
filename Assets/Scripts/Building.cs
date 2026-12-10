using System;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

[Serializable]
public struct Floor
{
    public string name;
    public List<Room> rooms;
    public float height;
}

public class Building : MonoBehaviour
{
    [SerializeField]
    private List<Floor> floors;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [ContextMenu("Rebuild")]
    void Rebuild()
    {
        for (int k = transform.childCount - 1; k >= 0; k--)
            DestroyImmediate(transform.GetChild(k).gameObject);
        
        float currentHeight = 0f;
        for (int i = 0; i < floors.Count;i++)
        {
            Floor currentFloor = floors[i];
            float currentLength = 0f;
            
            for (int j = 0; j < currentFloor.rooms.Count;j++)
            {
                Room currentRoom = currentFloor.rooms[j];
                #if UNITY_EDITOR
                    Room instance = (Room)UnityEditor.PrefabUtility.InstantiatePrefab(currentRoom, transform);
                #else
                    Room instance = Instantiate(roomPrefab, transform);
                #endif
                currentLength += currentRoom.Width / 2f;
                Debug.Log($"{currentRoom.name}: width = {currentRoom.Width}");
                instance.transform.localPosition = new Vector3(currentLength, currentHeight, 0f);
                //instanciar habitacion teniendo en cuenta todos los offsets
                currentLength += currentRoom.Width/2f;
            }

            currentHeight += currentFloor.height;
        }
    }
}
