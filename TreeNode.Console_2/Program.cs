using System;
using System.Collections.Generic;
using System.IO;
using TreeNode.Library;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Inserisci il percorso file: ");
        string path = Console.ReadLine();

        TreeNode<string> root = BuildTree(path);

        Console.WriteLine("DFS:");
        DFS(root, null);
    }

    static void DFS(TreeNode<string> nodo, TreeNode<string> padre)
    {
        if (nodo == null)
            return;

        // Se è la radice, stampa sé stessa come padre
        if (padre == null)
            Console.WriteLine($"{nodo.Value} {nodo.Value}");
        else
            Console.WriteLine($"{nodo.Value} {padre.Value}");

        foreach (var figlio in nodo.Nodes)
        {
            DFS(figlio, nodo);
        }
    }

    static TreeNode<string> BuildTree(string path)
    {
        var lastNodeAtLevel = new Dictionary<int, TreeNode<string>>();
        TreeNode<string> root = null;

        foreach (var line in File.ReadLines(path))
        {
            int level = 0;

            while (level < line.Length && line[level] == '-')
                level++;

            string value = line.Substring(level);

            var node = new TreeNode<string> { Value = value };

            if (level == 0)
            {
                root = node;
            }
            else
            {
                var parent = lastNodeAtLevel[level - 1];
                parent.Nodes.Add(node);
            }

            lastNodeAtLevel[level] = node;
        }

        return root;
    }
}