namespace FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

public class ConditionalJumpInstruction: IFishInstruction
{        
    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
