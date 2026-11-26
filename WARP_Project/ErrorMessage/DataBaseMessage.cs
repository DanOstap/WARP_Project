namespace WARP_Project.ErrorMessage;

public class DataBaseMessage
{
    public void MessageNull()
    {
        Console.WriteLine("Incorrect data, returned null");
    }

    public void MessageCantFindUser()
    {
        Console.WriteLine("Can't find the user with this argument");
    }
}
