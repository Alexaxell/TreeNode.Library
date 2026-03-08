using System.Collections.Generic;

namespace TreeNode.Library
{
    public class TreeNode<T>
    {
        public T Value { get; set; }
        public List<TreeNode<T>> Nodes { get; set; } = new();

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}