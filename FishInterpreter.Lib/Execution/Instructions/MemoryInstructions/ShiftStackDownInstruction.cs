namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class ShiftStackDownInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
