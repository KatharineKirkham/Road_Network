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
        
        //a function which returns the list of the nodes with the shortest cost, using Dijkstra's algorithm
        public List<Node> Dijkstra(Graph graph, Node startNode, Node targetNode)
        {
            List<Node> nodeList = graph.NodeList;
            int nodeNumber = graph.NodeList.Count;
            
            int startIndex = graph.GetIndexFromNode(startNode);
            int targetIndex = graph.GetIndexFromNode(targetNode);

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

            while (priorityQueue.Count != 0)//while priority queue isn't empty
            {
                //gets the next node in the queue
                priorityQueue.TryDequeue(out Node? currentNode, out float distance);

                //exits loop if target found
                if (currentNode!.Equals(targetNode))
                {
                    break;
                }

                //finds list of all neighbours
                List<Edge> edges = graph.GetNodeEdges(currentNode);

                //loops for all the edges a node has
                foreach (Edge edge in edges)
                {

                    //gets the weight of the edge between the two nodes
                    Node neighbourNode = edge.TargetNode;
                    int neighbourIndex = graph.GetIndexFromNode(neighbourNode);
                    float neighbourDistance = 0;
                    
                    //if nodes connect, add the edge weight to the current distance
                    if (graph.IsAdjacent(currentNode, neighbourNode))
                    {
                        if (distance.Equals(Int32.MaxValue))
                        {
                            break;
                        }
                        neighbourDistance = distance + edge.Weight;
                    }

                    //if the neighbour distance is greater than its previous distance
                    if (distances[neighbourIndex] > neighbourDistance)
                    {
                        //update the distance
                        distances[neighbourIndex] = neighbourDistance;

                        //update the previous node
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
