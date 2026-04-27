using BloodBank;

UserDatabase userDatabase = new();
BloodBankDatabase bankDatabase = new();

Authentication();



void Authentication()
{
    Console.WriteLine("Welcome to Blood Bank!");
    Console.WriteLine("Press 1 to Login");
    Console.WriteLine("Press 2 to Sign up");

    var input = Console.ReadKey();

    if (input.Key == ConsoleKey.D1)
    {
        Login();
    }
    else if (input.Key == ConsoleKey.D2)
    {
        SignUp();
    }
    else
    {
        Console.WriteLine("Bye");
    }
}


void Login()
{
    Console.WriteLine("Enter phone");
    string phone = Console.ReadLine();
    Console.WriteLine("Enter password");
    string password = Console.ReadLine();

    User user = userDatabase.Login(phone, password);

    if (user == null)
    {
        Console.WriteLine("Incorrect phone or password");
    }
    else
    {
        Dashboard(user);
    }
}

void SignUp()
{
    Console.WriteLine("Enter name");
    string name = Console.ReadLine();
    Console.WriteLine("Enter phone");
    string phone = Console.ReadLine();
    Console.WriteLine("Enter password");
    string password = Console.ReadLine();
    Console.WriteLine("Enter city");
    string city = Console.ReadLine();

    bool result = userDatabase.Signup(name, phone, password, city);

    if (result == true)
    {
        Console.WriteLine("Registration complete");
        User user = userDatabase.Login(phone, password);

        Dashboard(user);
    }
    else
    {
        Console.WriteLine("Registration failed");
    }
}

void Dashboard(User user)
{
    Bank bank = bankDatabase.GetBloodBank(user.City);
    string statistics = bank.GetStatistics();
    Console.WriteLine(statistics);

    Console.WriteLine("Press 1 if Donor. Press 2 if receiver");
    var input = Console.ReadKey();

    if (input.Key == ConsoleKey.D1)
    {
        Console.WriteLine("Enter blood group");
        string bloodType = Console.ReadLine();

        bool isValid = bank.IsValidBloodType(bloodType);

        if (isValid == false)
        {
            Console.WriteLine("Your blood is not acceptable");
        }

        Blood blood = new();
        blood.quantity = 10;
        blood.bloodType = "O+";

        bank.AddBlood(blood);

        Dashboard(user);
    }
    else if (input.Key == ConsoleKey.D2)
    {
        Console.WriteLine("Which bloodtype do you need ?");
    }
    else
    {
        Console.WriteLine("Bye");
    }
}