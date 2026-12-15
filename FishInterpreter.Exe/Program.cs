using FishInterpreter.Lib;
using FishInterpreter.Lib.Data;
using FishInterpreter.Lib.Execution.Instructions.MathInstructions;
using FishInterpreter.Lib.Execution.Pointer;
using FishInterpreter.Lib.Execution.Storage;
using System;
using System.IO;

Console.WriteLine("Write your fish code inside a fishcode.txt file and place it in the same directory as this one to execute it!");

if (!File.Exists(Directory.GetCurrentDirectory() + @"\fishcode.txt"))
{    
    Console.WriteLine("File does not exist, unfortunately!");
    Console.WriteLine("Press anything to continue.");

    Console.ReadKey();
    Environment.Exit(0);
}

Console.WriteLine("Please type in your input stream if needed, otherwise, hit enter to leave it empty:");
string? inputStream = Console.ReadLine();
InstructionStorage instructionStorage = new();

Console.WriteLine("Please type in your input stack (space separated) if needed, otherwise, hit enter to leave it empty:");
string? inputStack = Console.ReadLine();
var memory = new FishMemory();

if (inputStack != null)
{
    foreach (string token in inputStack.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        if (double.TryParse(token, out double value))
        {
            memory.PushToStack(value);
        }
    }
}

string code = File.ReadAllText(Directory.GetCurrentDirectory() + @"\fishcode.txt");
instructionStorage.ParseInput(code);


Interperter interperter = new Interperter(
    new IndexPointer(),
    instructionStorage,
    memory,
    inputStream);

var cts = new CancellationTokenSource();

Task<string> executionTask = interperter.RunFishCodeAsync(cts.Token);

Console.WriteLine("Program running. Press ESC to cancel.");

while (!executionTask.IsCompleted)
{
    if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
    {
        cts.Cancel();
        Console.WriteLine("Cancellation requested.");
        break;
    }

    await Task.Delay(100);
}

try
{
    string output = await executionTask;
    Console.WriteLine(output);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Execution cancelled.");
}

Console.ReadLine();
