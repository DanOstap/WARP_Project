namespace WARP_Project.ErrorMessage;

public class DataBaseMessage
{
    public object MessageNull() { 
        Console.WriteLine("Incorrect data, returned null");
        return null;
    }

    public object MessageCantFindUser()
    {
        Console.WriteLine("Can't find the user with this argument");
        return null;
    }
}