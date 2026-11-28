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
        public Node? GetNode(string name)
        {
            Node? foundNode = NodeList.FirstOrDefault(x => x.Name == name);
            return foundNode;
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
            List<Edge> edges = new List<Edge>();
            int nodeIndex = GetIndexFromNode(searchNode);
            for (int i = 0; i < AdjList[nodeIndex].Count; i++)
            {
                edges.Add(AdjList[nodeIndex][i]);
            }
            return edges;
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

        //Returns the node from a string
        public Node GetNodeFromString(string name)
        {
            foreach (Node node in NodeList)
            {
                if (node.Name == name)
                {
                    return node;
                }
            }
            return null;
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
                //Add the edge in the lists for both node1 and node2
                int index1 = GetIndexFromNode(node1);
                int index2 = GetIndexFromNode(node2);
                AdjList[index1].Add(new Edge(node1, node2, weight));
                AdjList[index2].Add(new Edge(node2, node1, weight));
            }
        }

    }
}
