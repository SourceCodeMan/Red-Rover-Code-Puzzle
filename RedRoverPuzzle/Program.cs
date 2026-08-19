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
            //capture string input #TODO verify method of capturing string input from user is correct; hardcoded for now
            // #TODO handle malformed inputs like missing/extra parenthesis, commas
            string input = "(id, name, email, type(id, name, customFields(c1, c2, c3)), externalId)";

            DefaultOrdering(input);
            AlphabeticalOrdering(input);
        }
        static void DefaultOrdering(string input)
        {
            // parent nodes vs child nodes
            int nodeLevel = 0;
            // split string into array
            string[] inputSplit = input.Split(',');
            // rebuild output 
            StringBuilder lineToPrint = new StringBuilder();

            for (int i = 0; i < inputSplit.Length; i++)
            {
                // remove parenthesis (after node identification)
                if (inputSplit[i].Contains('('))
                {

                    if (i > 0 && i < inputSplit.Length)
                    {
                        for (int j = 0; j < nodeLevel; j++)
                        {
                            lineToPrint.Append("\t");
                        }
                        // add dashes 
                        lineToPrint.Append("- ");
                        // add content
                        lineToPrint.Append(inputSplit[i].Substring(0, inputSplit[i].IndexOf("(")).Trim());
                        // print to user
                        lineToPrint.AppendLine();
                        nodeLevel++;
                    }
                    inputSplit[i] = inputSplit[i].Substring(inputSplit[i].IndexOf("(") + 1); // remove paren and child node name
                }

                // add tabs based on nodes
                for (int j = 0; j < nodeLevel; j++)
                {
                    lineToPrint.Append("\t");
                }

                if (inputSplit[i].Contains(')'))
                {
                    int c = inputSplit[i].Count(x => x == ')'); //count how many end paren
                    nodeLevel = nodeLevel - c; //adjust node level based on how many end paren
                    inputSplit[i] = inputSplit[i].Replace(")", ""); //remove end paren
                }

                // add dashes 
                lineToPrint.Append("- ");
                // add content
                lineToPrint.Append(inputSplit[i].Trim());
                // print to user
                lineToPrint.AppendLine();
            }

            //finally print to user
            Console.WriteLine(lineToPrint.ToString());
            //#TODO missing "Type"
        }

        static void AlphabeticalOrdering(string input)
        {
            //if input is not malformed i should be able to assume equal open and close paren
            int countOfOpenParen = input.Count(x => x == '(');
            int[] startPosition = new int[countOfOpenParen];
            int[] endPosition = new int[input.Count(x => x == ')')];
            StringBuilder lineToPrint = new StringBuilder();

            //get index of open/close paren
            //#TODO check for linq functions for find char rather than iterate through string
            int position = 0; int openCounter = 0; int closeCounter = 0;
            foreach (var character in input)
            {
                if (character == '(')
                {
                    startPosition[openCounter] = position;
                    openCounter++;
                }
                if (character == ')')
                {
                    endPosition[closeCounter] = position;
                    closeCounter++;
                }
                position++;
            }
            //endPosition needs reversed to capture the correct end paren for each node
            Array.Reverse(endPosition);

            //create array of nodes
            string[] nodes = new string[countOfOpenParen];
            for (int i = 0; i < countOfOpenParen; i++)
            {
                string temp = input.Substring(startPosition[i] + 1, endPosition[i] - startPosition[i] - 1);

                //strip out internal nodes
                if (i < countOfOpenParen - 1)
                {
                    i++;
                    temp = temp.Replace(input.Substring(startPosition[i] + 1, endPosition[i] - startPosition[i] - 1), "");
                    i--;
                }

                //sort alphabetical
                string[] temp1 = temp.Replace("(", "").Replace(")", "").Split(',').Select(x => x.Trim()).ToArray();
                Array.Sort(temp1);
                foreach (var item in temp1)
                {
                    //add tabs
                    for (int j = 0; j < i; j++)
                    {
                        lineToPrint.Append("\t");
                    }
                    // add dashes 
                    lineToPrint.Append("- ");
                    //add content
                    lineToPrint.Append(item.Trim());
                    // print to user
                    lineToPrint.AppendLine();
                }
            }

            //finally print to user
            Console.WriteLine(lineToPrint.ToString());
        }


    }
}
