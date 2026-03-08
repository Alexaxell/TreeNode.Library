using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TreeNode.Library;

namespace TreeNode
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Inserisci il percorso file: ");
            string filePath = Console.ReadLine();

            var nodes = new Dictionary<string, TreeNode<string>>();
            TreeNode<string> head = null;

            var streamReader = new StreamReader(filePath);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("DATI:");
            Console.ResetColor();
            Console.WriteLine();

            while (!streamReader.EndOfStream)
            {
                var line = streamReader.ReadLine();
                Console.WriteLine(line);

                string[] campi = line.Split(" ");

                string figlio = campi[0];
                string padre = campi[1];

                // Creo nodo figlio se non esiste
                if (!nodes.ContainsKey(figlio))
                    nodes[figlio] = new TreeNode<string> { Value = figlio };

                // Creo nodo padre se non esiste
                if (!nodes.ContainsKey(padre))
                    nodes[padre] = new TreeNode<string> { Value = padre };

                if (figlio == padre)
                {
                    head = nodes[figlio];
                }
                else
                {
                    nodes[padre].Nodes.Add(nodes[figlio]);
                }
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("DATI -> ALBERO");
            Console.ResetColor();
            Console.WriteLine();

            PrintTree(head, 0);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("ALBERO -> DATI");
            Console.ResetColor();
            Console.WriteLine();

            DFS(head, null);

        }

        static void PrintTree(TreeNode<string> node, int level)
        {
            Console.WriteLine(new string('-', level) + node.Value);

            foreach (var child in node.Nodes)
            {
                PrintTree(child, level + 1);
            }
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
    }
}