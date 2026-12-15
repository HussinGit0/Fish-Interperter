namespace FishInterpreter.Lib.Execution.Instructions.MemoryInstructions;

public class PushStackLengthInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
