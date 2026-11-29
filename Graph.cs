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
        private readonly List<List<Edge>> adjList = new();
        private readonly List<Node> nodeList = new();

        //Returns an empty Node if it doesn't exist 
        public Node? GetNodeFromName(string name)
        {
            return nodeList.FirstOrDefault(x => x.Name == name);
        }
        
        public List<Node> GetAllNodes()
        {
            return nodeList;
        }

        //Returns a list of all edges connected to node
        public List<Edge> GetNodeEdges(Node searchNode) 
        {
            int nodeIndex = GetIndexFromNode(searchNode);
            if (nodeIndex == -1)
            {
                throw new ArgumentException("Node doesn't exist");
            }
            return adjList[nodeIndex];
        }

        public int GetNodeNumber() 
        {
            return nodeList.Count; 
        }

        //Returns true if node1 and node2 share an edge
        public bool IsAdjacent(Node node1, Node node2) 
        {
            List<Edge> edges = GetNodeEdges(node1);
            foreach (Edge edge in edges) 
            {
                if (edge.TargetNode.Equals(node2))
                {
                    return true;
                }
            }
            return false;
        }
        
        //Returns the index from vertexList of a node
        public int GetIndexFromNode(Node node)
        {
            for (int i = 0; i < nodeList.Count; i++)
            {
                if (node.Equals(nodeList[i]))
                    return i;
            }
            return -1;
        }


        //Adds a node to NodeList and creates an empty list in AdjList
        protected void InsertNode(string name, string type, float x, float y)
        {
            nodeList.Add(new Node(name, type, x, y));
            adjList.Add(new List<Edge>());
        }

        //Adds an edge into AdjList for both nodes
        protected void InsertEdge(string sNode1, string sNode2, int weight)
        {
            Node? node1 = GetNodeFromName(sNode1);
            Node? node2 = GetNodeFromName(sNode2);

            if (node1 == null || node2 == null)
            {
                throw new ArgumentException("Node doesn't exist");
            }
            else if (node1.Equals(node2)) 
            {
                throw new InvalidOperationException("Cannot insert an edge between the same nodes");
            }
            else if (IsAdjacent(node1, node2)) 
            {
                throw new InvalidOperationException($"Edge already exists between {sNode1} and {sNode2}");
            }
            else
            {
                //Add the edge in the lists for both node1 and node2
                int index1 = GetIndexFromNode(node1);
                int index2 = GetIndexFromNode(node2);
                adjList[index1].Add(new Edge(node1, node2, weight));
                adjList[index2].Add(new Edge(node2, node1, weight));
            }
        }

    }
}
