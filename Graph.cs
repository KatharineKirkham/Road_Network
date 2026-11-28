using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;

namespace RoadMapping
{
    public class Graph
    {
        public List<Edge> adjList;
        public List<Node> nodeList;

        public int NodeNumber {get; set;}
        public int EdgeNumber { get; set;}

        public Graph()
        {
            adjList = new List<Edge>();
            nodeList = new List<Node>();

            //initially graph is empty
            NodeNumber = 0;
            EdgeNumber = 0;
        }

        //Returns an empty Node if it doesn't exist 
        public Node? GetNode(string name)
        {
            Node? foundNode = nodeList.FirstOrDefault(x => x.Name == name);
            return foundNode;
        }

        //Returns the weight between 2 different nodes
        public float? GetEdgeWeight(Node node1, Node node2)
        {
            if (node1 == null || node2 == null) return null;
            if (node1.Equals(node2)) return null;

            for (int i = 0; i < adjList.Count; i++) 
            {
                Edge edge= adjList[i];
                if (edge.Node1.Equals(node1) && edge.Node2.Equals(node2))
                {
                    return edge.Weight;
                }
                else if (edge.Node1.Equals(node2) && edge.Node2.Equals(node1))
                {
                    return edge.Weight;
                }
            }
            return null;
        }

        //Checks all the edges to see if they are connected to searchNode
        public List<Node> GetNodeNeighbours(Node searchNode)
        {
            List<Node> neighbours = new List<Node>();

            for (int i = 0; i < NodeNumber; i++)
            {
                if (adjList[i].Node1.Equals(searchNode) || adjList[i].Node2.Equals(searchNode))
                {
                    neighbours.Add(adjList[i].Node2);
                }
                else if (adjList[i].Node2.Equals(searchNode))
                {
                    neighbours.Add((Node)adjList[i].Node1);
                }
            }
            return neighbours;
        }
        
        //not sure if needed
        public bool IsAdjacent(Node node1, Node node2) 
        {
            for (int i = 0; i < EdgeNumber; i++)
            {
                if (adjList[i].Node1.Equals(node1) && adjList[i].Node2.Equals(node2))
                {
                    return true;
                }
                else if (adjList[i].Node1.Equals(node2) && adjList[i].Node2.Equals(node1))
                {
                    return true;
                }
            }
            return false;
        }

        //Returns the index from vertexList of a node from string
        public int GetIndexFromString(string name)
        {
            for (int i = 0; i < NodeNumber; i++)
            {
                if (name == nodeList[i].Name)
                    return i;
            }
            return -1;
        }
        
        //Returns the index from vertexList of a node
        public int GetIndexFromNode(Node node)
        {
            for (int i = 0; i < NodeNumber; i++)
            {
                if (node == nodeList[i])
                    return i;
            }
            return -1;
        }

        //Returns the node from a string
        public Node GetNodeFromString(string name)
        {
            int index = GetIndexFromString(name);
            return nodeList[index];
        }


        //a procedure to add another vertex to the matrix 
        protected void InsertNode(string name, string type, float x, float y)
        {
            nodeList.Add(new Node(name, type, x, y));
        }

        //a procedure which creates an edge between two vertices
        protected void InsertEdge(string sNode1, string sNode2, int weight)
        {
            Node node1 = GetNodeFromString(sNode1);
            Node node2 = GetNodeFromString(sNode2);

            if (node1 == null || node2 == null)
            {
                throw new NullReferenceException();
            }
            else if (node1.Equals(node2)) 
            {
                throw new Exception("Cannot insert an edge between the same nodes");
            }
            else if (IsAdjacent(node1, node2)) 
            {
                throw new Exception($"Edge already exists between {sNode1} and {sNode2}");
            }
            //if the indices aren't the same and an edge doesn't already exist
            else
            {
                adjList[index1, index2] = weight;
                adjList[index2, index1] = weight;
                adjList.Add(new Edge(node1, node2, weight));
            }
        }

    }
}
