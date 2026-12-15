namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class ShiftStackUpInstruction : IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
