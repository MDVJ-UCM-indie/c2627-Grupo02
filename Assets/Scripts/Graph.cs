using System.Collections.Generic;
using UnityEngine;

public struct Vertex
{
    public Node to;
    public Interactable through;
}

public struct Node
{
    public Room room;
    public HashSet<Vertex> exits;

}

public class Graph
{
    private Dictionary<Room, Node> rooms;
    public IEnumerable<Node> Nodes => rooms.Values;
    public Graph()
    {
        rooms = new Dictionary<Room, Node>();
    }

    public Node getRoomNode(Room room)
    {
        return rooms[room];
    }

    public void AddNode(Node node)
    {
        rooms.Add(node.room, node);
    }

    public void Connect(Node nodeA, Node nodeB, Interactable fromA, Interactable fromB)
    {
        nodeA.exits.Add(new Vertex { to = nodeB, through = fromA });
        nodeB.exits.Add(new Vertex { to = nodeA, through = fromB });
    }
}
