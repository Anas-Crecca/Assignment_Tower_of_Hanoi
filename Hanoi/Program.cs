namespace Hanoi;

class Program
{

    static void Main(string[] args)
    {
        string mode = args[0];
        
        
        if(args.Length == 2)
            {
                try
                {
                int number = int.Parse(args[1]);
                if(number != 0)
                    {
                        if(mode == "-Recursive")
                        {
                            Console.WriteLine("Tower with" + number + "Disks solved recursivly.");
                            RecursiveTower(number, "(A)", "(C)", "(B)");
        
                        }else if(mode == "-Iterative")
                        {
                            IterativeTower(number);
                    
                        }
                    }
                    else
                    {
                        Console.WriteLine("Please provide a number larger than 0.");
                    }
            }
            catch
            {
                Console.WriteLine($"Unable to parse '{args[1]}' please provide a number!");
            }
        }
        else
        {
            Console.WriteLine("Please specify -Recursive or -Iterative and dont forget to provide a number of disks!");
        }
        }

    static void RecursiveTower(int n, string From, string To, string Other)
    {
        if (n == 0)
        {
            return;
        }
        RecursiveTower(n-1, From, Other, To);
        Console.WriteLine("Moved " + n +" from "+ From +" to " + To);
        RecursiveTower(n-1, Other, To, From);
        
    }
    static void IterativeTower(int n)
    {
        string[] rodNames = {"(A)","(B)", "(C)"};
        Stack<int> Rod1 = new Stack<int>();
        Stack<int> Rod2 = new Stack<int>();
        Stack<int> Rod3 = new Stack<int>();
        int totalMoves = (int)Math.Pow(2,n) - 1;

        for(int i = n; i > 0; i--)
        {
            Rod1.Push(i);
        }
        if (n % 2 == 0)
        {
            // flip where the disks end up if even
            rodNames[1] = "(C)";
            rodNames[2] = "(B)";
        }
        Console.WriteLine("Tower with " + n + "Disks solved iterativly.");
        for (int i = 1; i <= totalMoves; i++)
        {
            if(i%3 == 0)
            {
                //Rod2 <-> Rod3
                if (Rod3.Count == 0 || (Rod2.Count > 0 && Rod2.Peek() < Rod3.Peek()))
                {
                    Console.WriteLine("Move "+ Rod2.Peek() + " from " + rodNames[1] + " to " + rodNames[2]);
                    Rod3.Push(Rod2.Pop());
                    //Console.WriteLine(Rod3.Peek()); (for debugging)
                }
                else
                {
                    Console.WriteLine("Move "+ Rod3.Peek() + " from " + rodNames[2] + " to " + rodNames[1]);
                    Rod2.Push(Rod3.Pop());
                    //Console.WriteLine(Rod2.Peek());
                }
            }
            else if(i%3 == 1)
            {
                //Rod1 <-> Rod3
                if (Rod3.Count == 0 || (Rod1.Count > 0 && Rod1.Peek() < Rod3.Peek()))
                {
                    Console.WriteLine("Move "+ Rod1.Peek() + " from " + rodNames[0] + " to " + rodNames[2]);
                     Rod3.Push(Rod1.Pop());
                     //Console.WriteLine(Rod3.Peek());
                }
                else
                {
                    Console.WriteLine("Move "+ Rod3.Peek() + " from " + rodNames[2] + " to " + rodNames[0]);
                    Rod1.Push(Rod3.Pop());
                    // Console.WriteLine(Rod1.Peek()); 
                }
            }
            else
            {
                //Rod1 <-> Rod2
                if (Rod2.Count == 0 || (Rod1.Count > 0 && Rod1.Peek() < Rod2.Peek()))
                {
                    Console.WriteLine("Move "+ Rod1.Peek() + " from " + rodNames[0] + " to " + rodNames[1]);
                    Rod2.Push(Rod1.Pop());
                    //Console.WriteLine(Rod2.Peek());
                }
                else
                {
                    Console.WriteLine("Move "+ Rod2.Peek() + " from " + rodNames[1] + " to " + rodNames[0]);
                    Rod1.Push(Rod2.Pop());
                    //Console.WriteLine(Rod1.Peek());
                }
            }
        }
    }
}
