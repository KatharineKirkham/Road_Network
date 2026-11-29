using RoadMapping;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoadMapping
{
    public class RouteFinder
    {
        private float overallCost;
        
        //returns the list of the nodes with the shortest cost, using Dijkstra's algorithm
        public List<Node> Dijkstra(Graph graph, Node startNode, Node targetNode)
        {
            int nodeNumber = graph.GetNodeNumber();
            
            int startIndex = graph.GetIndexFromNode(startNode);
            int targetIndex = graph.GetIndexFromNode(targetNode);


            //check if nodes are null
            if (startIndex == -1 || targetIndex == -1)
            {
                throw new ArgumentException("Node doesn't exist");
            }

            Node[] previous = new Node[nodeNumber];

            //set all distances to max value
            float[] distances = new float[nodeNumber];
            for (int i = 0; i < distances.Count(); i++)
            {
                distances[i] = Int32.MaxValue;
            }

            PriorityQueue<Node, float> priorityQueue = new();

            //sets distance to 0 on start node  
            distances[startIndex] = 0;
            priorityQueue.Enqueue(startNode, 0);

            while (priorityQueue.Count != 0)
            {
                priorityQueue.TryDequeue(out Node? currentNode, out float distance);

                List<Edge> edges = graph.GetNodeEdges(currentNode);

                //loops for all the edges a node has
                foreach (Edge edge in edges)
                {
                    Node neighbourNode = edge.TargetNode;
                    int neighbourIndex = graph.GetIndexFromNode(neighbourNode);
                    float neighbourDistance = 0;
                    
                    //if nodes connect, add the edge weight to the current distance
                    if (graph.IsAdjacent(currentNode, neighbourNode))
                    {
                        neighbourDistance = distance + edge.Weight;
                    }

                    //if the neighbour distance is greater than its previous distance, update distances and previous
                    if (distances[neighbourIndex] > neighbourDistance)
                    {
                        distances[neighbourIndex] = neighbourDistance;
                        previous[neighbourIndex] = currentNode;

                        priorityQueue.Enqueue(neighbourNode, neighbourDistance);
                    }
                }
            }
            
            //check if route exists
            if (distances[targetIndex].Equals(Int32.MaxValue)) 
            {
                overallCost = Int32.MaxValue;
                throw new Exception("Route doesn't exist between nodes");
            }

            overallCost = distances[targetIndex];


            List<Node> result = new List<Node>();

            Node nextNode = targetNode;
            while (nextNode != null) 
            {
                result.Add(nextNode);
                nextNode = previous[graph.GetIndexFromNode(nextNode)];
            }
            result.Reverse();


            //return list of nodes
            return result;
        }
        
        //a function which returns the overall time of the quickest journey
        public float GetRouteTiming()
        {
            return overallCost;
        }
    }
}
