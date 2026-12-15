namespace FishInterpreter.Lib.Execution.Instructions.IOInstructions;

public class ReadStringInstruction: IFishInstruction
{
    private char _readModeToggler;

    public char ReadModeToggler => _readModeToggler;
    
    public ReadStringInstruction(char stringChar)
    { 
        _readModeToggler = stringChar;
    }

    public void Execute(Interperter interperter)
    {
        interperter.ExecuteInstruction(this);
    }
}
