namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class SwapTopThreeInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
