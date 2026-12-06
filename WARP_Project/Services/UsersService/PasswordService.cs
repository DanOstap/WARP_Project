namespace WARP_Project.Services.UsersService;

public class PasswordService
{
    public char[,] allSymbols = new char[4, 29]
    {
        { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z', 'A', 'B', 'C' },

        { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'a', 'b', 'c' },

        { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '1', '2', '3', '4', '5', '6', '7', '8' },

        { '!', '@', '#', '$', '%', '^', '&', '*', '(', ')', '_', '+', '-', '=', '[', ']', '{', '}', '|', ';', '\'', ':', '"', ',', '.', '/', '<', '>', '?' }
    };

    public async Task<string> GenerateNewPassword()
    {
        Random rnd_lenght = new Random();
        int password_lenght = rnd_lenght.Next(7, 20);
        char[] password = new char[password_lenght];
        for (int i = 0; i < password_lenght; i++)
        {

            password[i] = allSymbols[rnd_lenght.Next(0, 4), rnd_lenght.Next(0, 29)];
        }

        return new string(password);
        
    }
}