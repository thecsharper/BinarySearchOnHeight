var solver = new CompleteBinaryTreeNodeCount();

// Example 1: Full tree (7 nodes)
var root1 = new TreeNode();
root1.left = new TreeNode();
root1.right = new TreeNode();
root1.left.left = new TreeNode();
root1.left.right = new TreeNode();
root1.right.left = new TreeNode();
root1.right.right = new TreeNode();

Console.WriteLine(solver.CountNodes(root1)); // 7

// Example 2: Incomplete last level
var root2 = new TreeNode();
root2.left = new TreeNode();
root2.right = new TreeNode();
root2.left.left = new TreeNode();
root2.left.right = new TreeNode();
root2.right.left = new TreeNode();
// Missing right.right → only 6 nodes

Console.WriteLine(solver.CountNodes(root2)); // 6

public class TreeNode
{
    public TreeNode left, right;
    public TreeNode() { }
}

public class CompleteBinaryTreeNodeCount
{
    public int CountNodes(TreeNode root)
    {
        if (root == null) return 0;

        var height = GetHeight(root);

        var left = 0;
        var right = 2 << (height - 2); // 2^(h-1) nodes possible in last level

        // Binary search: find last existing node index in last level
        while (left <= right)
        {
            var mid = left + ((right - left) / 2);
            if (ExistsAtIndex(root, mid, height))
                left = mid + 1;
            else
                right = mid - 1;
        }

        // right is the last index that exists
        var lastLevelNodes = right + 1;

        return (1 << height) - 1 + lastLevelNodes;
    }

    // Height of tree (root = height h)
    private int GetHeight(TreeNode node)
    {
        var h = 0;
        while (node != null)
        {
            h++;
            node = node.left;
        }
        return h;
    }

    // Check if node at index 'idx' exists in last level (0-based)
    private bool ExistsAtIndex(TreeNode node, int idx, int height)
    {
        var level = 0;
        while (level < height - 1)
        {
            var half = 1 << (height - level - 2); // nodes in right subtree at current level
            if (idx >= half)
            {
                node = node.right;
                idx -= half;
            }
            else
            {
                node = node.left;
            }
            level++;
            if (node == null) return false;
        }
        return node != null;
    }
}