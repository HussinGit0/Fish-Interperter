namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class SwapTopTwoInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}


