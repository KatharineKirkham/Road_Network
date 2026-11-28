using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoadMapping
{
    public class Edge
    {
        public Node SourceNode { get; set; }
        public Node TargetNode { get; set; }
        public float Weight { get; set; }

        public Edge(Node source, Node target, float weight)
        {
            SourceNode = source;
            TargetNode = target;
            Weight = weight;
        }
    }
}
