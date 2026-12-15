namespace FishInterpreter.Lib.Execution.Instructions.MovementInstructions;

using FishInterpreter.Lib.Data;

public class RandomDirectionInstruction: IFishInstruction
{
    public readonly Vector[] Directions =
    new Vector[]
    {
    new Vector(0,1),
    new Vector(1,0),
    new Vector(0,-1),
    new Vector(-1,0)
    };

    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
