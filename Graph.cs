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

        //private int maxNodes = 60;
        //private int nodeNumber;
        //private int edgeNumber;



        public Graph()
        {
            adjList = new List<Edge>();
            nodeList = new List<Node>();
            //nodeList = new Node[maxNodes];//makes a list of the nodes for the matrix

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

        //a function which returns the weight of an edge between two nodes
        public int EdgeWeight(string node1, string node2)
        {
            int index1 = GetIndexFromString(node1);
            int index2 = GetIndexFromString(node2);

            if (IsAdjacent(index1, index2) == true)
            {
                return adjList[index1, index2];
            }
            else
            {
                return 0;
            }
        }

        //a function which returns the list of neighbours of a node
        public List<int> EdgeNeighbours(string node)
        {
            List<int> neighbours = new List<int>();
            int index = GetIndexFromString(node);

            for (int i = 0; i < NodeNumber; i++)
            {
                if (adjList[index, i] > 0)
                {
                    neighbours.Add(i);
                }
            }
            return neighbours;
        }

        //a procedure to add another vertex to the matrix 
        protected void InsertNode(string name, string type, float x, float y)
        {
            nodeList[nodeNumber++] = new Node(name, type, x, y);
        }

        //a procedure which creates an edge between two vertices
        protected void InsertEdge(string node1, string node2, int weight)
        {
            int index1 = GetIndexFromString(node1);
            int index2 = GetIndexFromString(node2);


            if (index1 == index2 || adjList[index1, index2] > 0)
            {

            }
            //if the indices aren't the same and an edge doesn't already exist
            else
            {
                adjList[index1, index2] = weight;
                adjList[index2, index1] = weight;
                edgeNumber++;
            }
        }

        //a function which returns true if there is a connection between two vertices
        private bool IsAdjacent(int index1, int index2)
        {
            if (adjList[index1, index2] > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
