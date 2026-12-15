namespace FishInterpreter.Lib.Execution.Instructions.CodeBoxInstructions;

public class PlaceOnCodeBoxInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
