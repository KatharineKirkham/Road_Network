using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoadMapping
{
    public class Edge
    {
        public Node Node1 { get; set; }
        public Node Node2 { get; set; }
        public float Weight { get; set; }

        public Edge(Node node1, Node node2, float weight)
        {
            Node1 = node1;
            Node2 = node2;
            Weight = weight;
        }
    }
}
