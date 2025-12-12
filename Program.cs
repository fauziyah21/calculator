// See https://aka.ms/new-console-template for more information
//(1)
/*Console.WriteLine("Hello, World!");
Console.WriteLine("Enter a number");
int number = int.Parse(Console.ReadLine()!);

if (number > 0)
{
    Console.WriteLine("number is positive");
}
else if (number < 0)
{
    Console.WriteLine("number is negative");
}
else
{
    Console.WriteLine("number is zero");



//(2)
Console.WriteLine("Enter a number (1-7)");
string day = Console.ReadLine()!;


switch (day.ToUpper())
{
    
    case "ONE":
       Console.WriteLine("Day 1 is sunday");
       break;

    case "TWO":
       Console.WriteLine("Day 2 is monday");
       break;

    case "THREE":
       Console.WriteLine("Day 3 is tuesday");
       break;

    case "FOUR":
       Console.WriteLine("Day 4 is wednesday");
       break;

    case "FIVE":
       Console.WriteLine("Day 5 is thursday");
       break;

    case "SIX":
       Console.WriteLine("Day 6 is friday");
       break;

    case "SEVEN":
       Console.WriteLine("Day 7 is saturday");
       break;
    
    default:
    Console.WriteLine("INVALID INPUT");
    break;
}






//(3)
Console.WriteLine("Enter first number");
int num2 = int.Parse(Console.ReadLine()!);

Console.WriteLine("Enter second number");
int num1 = int.Parse(Console.ReadLine()!);

if (num1 > num2)
{
    Console.WriteLine("first number is greater than second number");
}
else if (num2 < num1)
{
    Console.WriteLine($"{num2} is greater than {num1}");
}
else
{
    Console.WriteLine("both numbers are equal");
}


if (num1 > 1)
{
    Console.WriteLine($"{num1}  is positive");
}
else if (num2 > 1)
{
    Console.WriteLine($"{num2} is positive");
}
else
{
    Console.WriteLine("both numbers are negative");
}




//(4)
Console.WriteLine("Enter a number");
int number = int.Parse(Console.ReadLine()!);

if (number % 2 == 0)
{
    Console.WriteLine($"{number} is an even number");
}

if (number % 2 != 0)
{
    Console.WriteLine($"{number} is an odd number");
}








//(5)
Console.WriteLine("Enter number");
int number = int.Parse(Console.ReadLine()!);

fo

//(6)
for (int i = 1; i <= 100; i++)
{
    if (sum % 2 == 0)
    {
        sum =+ i;
    }
}











//(7)
/*Console.WriteLine("Enter a number");
int number = int.Parse(Console.ReadLine()!); 

for (int i = 0; i >= 12; i++)
{
    Console.WriteLine($"{number} * {i} = {number * i}" );
}



//(8)
for (int i = 50; i >= 0; i--)

{
    Console.WriteLine(i);
}




//(9)
const int CORECTNUMBER = 4;

Console.WriteLine("Enter a number between 1 and 10");
int number = int.Parse(Console.ReadLine()!);

while (number != CORRECTNUMBER)
{
    Console.WriteLine("Try again. Enter a Number");
    int number = int.Parse(Console.ReadLine()!);


    if (number == CORRECTNUMBER)
    {
        Console.WriteLe(" Cogratulations! you guessed right. 4 is the correct number");
}

}











//(10)
Console.WriteLine("Enter a 6 character password");
string input = Console.ReadLine()!;

while (input.Lenth != 6)
{
    Console.WriteLine("Invalid password. please enter a 6 character password");
    Console.Write("Enter again");
    string input =Console.ReadLine()!;

    if (input.Length == 6)
    {
        Console.WriteLine("Password saved");
    }
}







//(11)
/*do
{
    Console.WriteLine("Add numbers");
    Console.WriteLine("Subtract numbers");
    Console.WriteLine("Exit");

    Console.WriteLine("input your choice");
    string input = Console.ReadLine();

    if(choice == Add numbers)
    {
        Console.WriteLine("Enter first number");
        int  num1 = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Enter second number");
        int  num2 = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
        
        if(choice == subtract numbers)
    {
        Console.WriteLine("Enter first number");
        int  num1 = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Enter second number");
        int  num2 = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
    }

    }


} while (choice != exit);






//(12)
do
{
    Console.WriteLine("Enter your age between (1-120)");
    int age = int.Parse(Console.ReadLine()!);
    if (age < 1 $$ > 120)
    {
        Console.ReadLine("invalid age. Please enter again");
        int age = int.Parse(Console.ReadLine()!);

    }



} while (age >1 $$ age < 120);
 Console.WriteLine($"your age is {age}");








string word = "Primemart".ToLower();

bool isFound = false;
for (int a = 0; a < word.length; a++)
{
        char c = word[a];
    for (int f = 0; f < word.length; f++)
    {
       if (a != f)
       {
        if (c == word[f])
        {
           isFound = true;
           break; 
        }
       } 
    }


if (isFound == false)
{
    Console.WriteLine($"{c} is the first non reapeting character");
    break;
}
isFound = false;
}

if (isFound == true)
{
    Console.WriteLine("All characters are the same");
}*/


// See https://aka.ms/new-console-template for more information
bool flag = true;
while(flag)
{
Console.WriteLine("Enter first number");
int number = int.Parse(Console.ReadLine()!);

Console.WriteLine("Enter an Operator (+, -, /, *, %)");
string Operator = Console.ReadLine()!;

Console.WriteLine("Enter second number number ");
    int num2 = int.Parse(Console.ReadLine()!);

    int result = CalculateEngine(firstOperand, Op, secondOperand);





    switch (Operator)
    {
        case "+":
            Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
            break;
        case "-":
            Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
            break;
        case "/":
            Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
            break;
        case "*":
            Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
            break;
        case "%":
            Console.WriteLine($"{num1} % {num2} = {num1 % num2}");
            break;



    }
Console.WriteLine("Do you want to do another calculation? yes/no");
Console.WriteLine("if yes enter y if no enter n");
string input = Console.ReadLine()!;

string UserInput  ="yes";
string Userinput = "no";

if (input == y || input == n)
    
do
{
   double CalculateEngine(double argOperand1, string argOp, double argOperand2)

    double result = argOp switch
    "+" => argOperand1
}while (input == y);

do
{
   Console.WriteLine("Thank you for using this calculator") ;
} while (input == "n");





