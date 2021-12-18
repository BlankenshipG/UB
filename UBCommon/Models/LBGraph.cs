using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UBCommon.Models {
    public class LBGraph {
        public List<LBNode> Nodes { get; set; } = new List<LBNode>();

        [NonSerialized]
        public Dictionary<uint, LBNode> NodeLookup = new Dictionary<uint, LBNode>();

        private uint _idGen = 1;
        public void AddNode(LBNode node) {
            node.Id = _idGen++;
            Nodes.Add(node);
        }

        public LBNode FindNodeById(uint id) {
            if (NodeLookup.Count != Nodes.Count)
                BuildEdgeNodeCaches();

            if (NodeLookup.TryGetValue(id, out LBNode ret)) {
                return ret;
            }
            return null;
        }

        public double Cost(LBNode a, LBNode b) {
            var cost = 1;
            if (b.Type == LBNode.NodeType.Portal)
                cost = 2;
            else if (b.Type == LBNode.NodeType.Dungeon)
                cost = 3;

            return 1;
        }

        public void BuildEdgeNodeCaches() {
            NodeLookup = new Dictionary<uint, LBNode>();
            if (Nodes == null)
                return;
            foreach (var node in Nodes) {
                if (node != null)
                    NodeLookup.Add(node.Id, node);
            }

            foreach (var node in Nodes) {
                if (node != null)
                    node.EdgeNodes = node.Edges == null ? new List<LBNode>() : node.Edges.Select(e => NodeLookup[e.OtherNodeId]).ToList();
            }
        }

        public void Serialize(BinaryWriter writer) {
            writer.Write((uint)Nodes.Count);
            foreach (var node in Nodes) {
                node.Serialize(writer);
            }
        }

        public void Deserialize(BinaryReader reader) {
            var nodeCount = reader.ReadUInt32();
            for (var i = 0; i < nodeCount; i++) {
                var node = new LBNode();
                node.Deserialize(reader);
                Nodes.Add(node);
            }
        }
    }
}
