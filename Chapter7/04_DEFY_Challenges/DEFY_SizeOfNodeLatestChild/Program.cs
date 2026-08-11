// 2013 project: none. This DEFY challenge is independent of the Java-to-C# translation.
// Modernization: the challenge is now independent of Windows Forms and has a documented tie-breaking rule.

namespace DEFY.SizeOfNodeLatestChild;

internal sealed class Node(string name, params Node[] children)
{
    public string Name { get; } = name;
    public IReadOnlyList<Node> Children { get; } = children;
}

internal static class NodeSearch
{
    public static Node FindDeepestLatestLeaf(Node root)
    {
        var best = root;
        var bestDepth = -1;
        var order = 0;
        var bestOrder = -1;

        void Visit(Node node, int depth)
        {
            var currentOrder = order++;
            if (node.Children.Count == 0 && (depth > bestDepth || (depth == bestDepth && currentOrder > bestOrder)))
            {
                best = node;
                bestDepth = depth;
                bestOrder = currentOrder;
            }
            foreach (var child in node.Children) Visit(child, depth + 1);
        }

        Visit(root, 0);
        return best;
    }
}

internal static class Program
{
    private static void Main()
    {
        var tree = new Node("root",
            new Node("left", new Node("left-leaf")),
            new Node("right", new Node("right-middle", new Node("latest-deepest-leaf"))));

        Console.WriteLine(NodeSearch.FindDeepestLatestLeaf(tree).Name);
    }
}
