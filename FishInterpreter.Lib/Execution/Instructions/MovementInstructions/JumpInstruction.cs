namespace FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

public class JumpInstruction : IFishInstruction
{
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
