namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class DuplicateValueInstruction : IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
