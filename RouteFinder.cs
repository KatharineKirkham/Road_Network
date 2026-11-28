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

            //set all previous nodes indices to -1
            Node[] previous = new Node[nodeNumber];

            //set all distances to max value
            float[] distances = new float[nodeNumber];
            for (int i = 0; i < distances.Count(); i++)
            {
                distances[i] = Int32.MaxValue;
            }

            //sets distance to 0 on start node
            int startIndex = graph.GetIndexFromNode(startNode);
            distances[startIndex] = 0;

            //enqueuing nodes to priority queue
            //priority queue takes a tuple of the node and the distance to that node
            var priorityQueue = new Queue<(Node, float)>();
            for (int i = 0; i < nodeNumber; i++)
            {
                priorityQueue.Enqueue((nodeList[i], distances[i]));
            }

            //update the queue to put the startNode first
            UpdateQueue(ref priorityQueue, startNode, 0);

            while (priorityQueue.Count != 0)//while priority queue isn't empty
            {
                //gets the next node in the queue
                var (currentNode, distance) = priorityQueue.Dequeue();
                
                //finds list of all neighbours
                List<Node> neighbours = graph.GetNodeNeighbours(currentNode);

                //loops for all the edges a node has
                for (int i = 0; i < neighbours.Count(); i++)
                {

                    //gets the weight of the edge between the two nodes
                    Node neighbourNode = neighbours[i];
                    int neighbourIndex = graph.GetIndexFromNode(neighbourNode);
                    float? weight = graph.GetEdgeWeight(currentNode, neighbours[i]);
                    float neighbourDistance = 0;
                    
                    //if nodes connect, add the edge weight to the current distance
                    if (weight != null)
                    {
                        if (distance.Equals(Int32.MaxValue))
                        {
                            distance = 0;
                        }
                        neighbourDistance = distance + (float) weight;
                    }

                    //if the neighbour distance is greater than its previous distance
                    if (distances[neighbourIndex] > neighbourDistance)
                    {
                        //update the distance
                        distances[neighbourIndex] = neighbourDistance;

                        //update the previous node
                        previous[neighbourIndex] = currentNode;

                        UpdateQueue(ref priorityQueue, neighbourNode, neighbourDistance);
                    }
                }
            }
            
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

        //a procedure to update the priority queue when a node needs to be updated
        private void UpdateQueue(ref Queue<(Node, float)> queue, Node node, float newDistance)
        {
            int count = queue.Count;

            //creates a temp array of nodes and distances
            (Node, float)[] temp = new (Node, float)[count];

            //dequeuing items and adding items into temp array 
            for (int i = 0; i < count; i++)
            {
                //dequeue the item, and split it
                var (dequeuedNode, dequeuedDistance) = queue.Dequeue();
                //string[] itemInfo = item.Split(",");


                //if item is same as node which has changed
                if (dequeuedNode.Equals(node))
                {
                    //add the new distance to the temp array
                    //temp[i] = itemInfo[0] + "," + newDistance.ToString();
                    temp[i] = (dequeuedNode, newDistance);
                }
                else
                {
                    //add the item to the temp array
                    temp[i] = (dequeuedNode, dequeuedDistance);
                }
            }

            SortArray(ref temp);

            //enqueue the items from the temp array
            for (int i = 0; i < count; i++)
            {
                var enqueueItem = temp[i];
                queue.Enqueue(enqueueItem);
            }
        }

        //a procedure to sort an array using insertion sort
        private void SortArray(ref (Node, float)[] temp)
        {
            for (int i = 1; i < temp.Count(); i++)
            {
                var (currentNode, currentDistance) = temp[i];

                int j = i - 1;
                var (previousNode,  previousDistance) = temp[j];
                while (j >= 0 && previousDistance > currentDistance)
                {
                    temp[j + 1] = temp[j];
                    j--;
                }
                temp[j + 1] = temp[i];
            }
        }
    }
}
