namespace FishInterpreter.Lib.Execution.Instructions.IOInstructions;

public class OutputTextInstruction: IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
