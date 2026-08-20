using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedRoverPuzzle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "(id, name, email, type(id, name, customFields(c1, c2, c3)), externalId)";

            List<List<string>> parentNodeList = new List<List<string>>();
            List<string> childNodeList = new List<string>();
            Stack<List<string>> parentStack = new Stack<List<string>>();
            StringBuilder token = new StringBuilder();

            Char[] charArray = input.ToCharArray();

            foreach (var item in charArray)
            {
                if (item == ',' && token.ToString().Trim() != string.Empty)
                {
                    if (parentStack.Count > 0) {
                        parentStack.Peek().Add(token.ToString().Trim());
                    }
                    else {
                        childNodeList.Add(token.ToString().Trim());
                    }
                    token.Clear();
                }
                else if (item == '(' && token.ToString().Trim() != string.Empty)
                {
                    List<string> parent = new List<string>();
                    parent.Add(token.ToString().Trim());
                    parentNodeList.Add(parent);
                    parentStack.Push(parent);
                    token.Clear();
                }
                else if (item == ')' && token.ToString().Trim() != string.Empty)
                {
                    string childName = token.ToString().Trim();
                    parentStack.Peek().Add(childName);
                    List<string> parent = parentStack.Pop();
                    if (parentStack.Count > 0) {
                        parentStack.Peek().Add(parent[0]);
                    }
                    else childNodeList.Add(parent[0]);
                    token.Clear();
                }
                else if ((item == '(' || item == ')') && token.ToString().Trim() == string.Empty)
                {
                    token.Clear();
                }
                else if (item == ',' && token.ToString().Trim() == string.Empty)
                {
                    token.Clear();
                }
                else
                {
                    token.Append(item);
                }
            }

            void PrintNodes(List<string> nodes, int depth, bool alphabetical)
            {
                IEnumerable<string> nodesToPrint = nodes;
                if (alphabetical)
                {
                    nodesToPrint = nodes.OrderBy(value => value);
                }

                foreach (string node in nodesToPrint)
                {
                    Console.WriteLine(new string(' ', depth * 2) + "- " + node);

                    List<string> parent = parentNodeList.FirstOrDefault(value => value[0] == node);
                    if (parent != null)
                    {
                        PrintNodes(parent.Skip(1).ToList(), depth + 1, alphabetical);
                    }
                }
            }

            PrintNodes(childNodeList, 0, false);
            Console.WriteLine();
            PrintNodes(childNodeList, 0, true);
            Console.ReadLine();
        }

    }
}
