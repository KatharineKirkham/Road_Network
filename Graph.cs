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
        public List<List<Edge>> AdjList;
        public List<Node> NodeList;

        public Graph()
        {
            AdjList = new List<List<Edge>>();
            NodeList = new List<Node>();
        }

        //Returns an empty Node if it doesn't exist 
        public Node? GetNodeFromName(string name)
        {
            return NodeList.FirstOrDefault(x => x.Name == name);
  
        }

        //Returns the weight between 2 different nodes
        public float? GetEdgeWeight(Node node1, Node node2)
        {
            if (node1 == null || node2 == null) return null;
            if (node1.Equals(node2)) return null;

            List<Edge> edges = GetNodeEdges(node1);
            foreach (Edge edge in edges)
            {
                if (edge.TargetNode == node2)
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
            List<Edge> edges = GetNodeEdges(searchNode);

            foreach (Edge edge in edges) 
            {
                neighbours.Add(edge.TargetNode);
            }
            return neighbours;
        }
        
        public List<Edge> GetNodeEdges(Node searchNode) 
        {
            int nodeIndex = GetIndexFromNode(searchNode);
            if (nodeIndex == -1)
            {
                throw new ArgumentException("Node doesn't exist");
            }
            return AdjList[nodeIndex];
        }

        //not sure if needed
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
            for (int i = 0; i < NodeList.Count; i++)
            {
                if (node.Equals(NodeList[i]))
                    return i;
            }
            return -1;
        }


        //a procedure to add another vertex to the matrix 
        protected void InsertNode(string name, string type, float x, float y)
        {
            NodeList.Add(new Node(name, type, x, y));
            AdjList.Add(new List<Edge>());
        }

        //a procedure which creates an edge between two vertices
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
            //if the indices aren't the same and an edge doesn't already exist
            else
            {
                //Add the edge in the lists for both node1 and node2
                int index1 = GetIndexFromNode(node1);
                int index2 = GetIndexFromNode(node2);
                AdjList[index1].Add(new Edge(node1, node2, weight));
                AdjList[index2].Add(new Edge(node2, node1, weight));
            }
        }

    }
}
