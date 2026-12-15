namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class CloseStackInstruction : IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
