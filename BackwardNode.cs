using System.Collections.Generic;

namespace lab_IS_c_
{
    public class BackwardNode
    {
        public string FactId { get; set; }
        public Rule AppliedRule { get; set; }
        public List<BackwardNode> Children { get; set; }
        public bool IsProven { get; set; }
        public bool IsGoal { get; set; }
        public int Depth { get; set; }
        public bool AlreadyKnown { get; set; }

        public BackwardNode(string factId, int depth = 0, bool isGoal = false)
        {
            FactId = factId;
            Children = new List<BackwardNode>();
            IsProven = false;
            Depth = depth;
            IsGoal = isGoal;
            AlreadyKnown = false;
        }

        public void AddChild(BackwardNode child)
        {
            Children.Add(child);
        }
    }
}