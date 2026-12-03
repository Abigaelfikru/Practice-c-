Console.WriteLine("Hello, World");
Console.WriteLine("were learning c£.");
Console.WriteLine("Hello, World!");
Console.WriteLine("today is saturday!");
Console.WriteLine();
Console.WriteLine("i have a party!");
Console.Write("one");
Console.Write("two");
Console.WriteLine();
// escape sequence
// 1. double quotes
Console.WriteLine("were \"learning\" c£");
// 2. tab
Console.WriteLine("col1\t\tcol2\t\tcol3");
Console.WriteLine("col1\t\tcol2\t\tcol3");
Console.WriteLine("col1\t\tcol2\t\tcol3");
Console.WriteLine("col1\t\tcol2\t\tcol3");
// 3. newline
Console.WriteLine("Name:abby\nAge:21\nprofession:student");
//backslash
Console.WriteLine("C:\\userhome\\newfiles\\abc.text");

//comments
// to comment out and uncomment cmd + /
// 1.single line comments
// initialize system login variables
// int loginAttempt = 0;
// const string username = "admin";
// const string password = "admin";

// 2.multiple line comments
/*  
this block of code calculates the revenue based on gross income.
this method is for quarter calculations.

*/
// static void CalculatesRevenue(double gross)
{

}

// 3.xml documentation comments- for documentation purpose
/// <summary> this method adds two double numbers </summary>
/// <param name="num1">first number to add</param>
/// <param name="num2">second number to add</param>
/// <returns>the sum of two numbers</returns>
// static double Add(double num1, double num2)
// {
//     return num1 + num2;
// }

//errors in programming
// 1. compile time errors- wrong/incorrect syntax
// console.WriteLine("hello");

//int num = 10;
//int num = 20;

// 2.run time error
//when assigned something other than numbers
// int number = int.Parse(Console.ReadLine()); 

//when assigned other than the assigned index
// int[] numbers = [ 1,2,3,4,5];
// int index = int.Parse(Console.ReadLine());
// Console.WriteLine(numbers[index]); 

// 3. logical error -wrong answer
int eq = 10 + 40 - 34 * 5 + 9 / 3;

//productivity tips
// 1.cw
Console.WriteLine();

// 2.tab completion
Console.WriteLine();

// 3. light bulb. // 4. go to definition -will open up a brand new code tab showing you the official, deep-level C# code structure written
Addition(10, 60); //calling

void Addition(int v1, int v2)
{
    Console.WriteLine(v1 + v2);
    Console.WriteLine();
}

//5.alt+f12 -to peek at the definition inside a tiny nested window without leaving the current file

//6.indentation. ctrl+k+d or cmd+shift+p then write format document
//7. get help f1

//variables and datatypes
//1.integer-whole numbers
int age; //declaration -creating varibale without placing any value into it.
age = 10; //assignment -value assigned
int year = 2023; //initialization -create variable and assign value at same time.
int result = 10 + 90 - 20 + 23;

// int number1 = 10;
// int number2 = 90;
// int calcResult = number1 + number2 - 20 + 23;
//2.floating point-decimal numbers
double discount = 20.05;

double tbase = 12.05;
double theight =10.05;
double tarea = (tbase + theight) / 2;
//3. character type-single character must be in a single quote
char sign = 'A';
//4. boolean type-true/false
bool isRightAnswer = true;
//5. string-text
string message = "i am learning c£";

//output variables
Console.WriteLine("the current year is " + year); //concatenation + -to join two or more strings (text)
Console.WriteLine("the discount is" + discount);
Console.WriteLine("is answer right? " + isRightAnswer);
Console.WriteLine("the alphabet is " + sign);
Console.WriteLine("what are u learning today? " + message);
Console.WriteLine("whats the answer?" + eq);
Console.WriteLine("my age is" + age);
Console.WriteLine("my result is" + result);

int number1 = 10;
int number2 = 20;
Console.WriteLine("the sum of " + number1 + " and " + number2 + " is " +  (number1 + number2));
Console.WriteLine(number1 + " " +number2);

string donotKnow = "10" + 10; 
Console.WriteLine(donotKnow);
//implicit type conversion -when compiler does without letting you know
//explicit type conversion -when you do the conversion

//string interpolation -more readable and convenient to code
Console.WriteLine($"the current year is {year}");
Console.WriteLine($"the sum of {number1} and {number2} is {number1 + number2}");
Console.WriteLine($"the sum of\n {number1} and {number2}\n is {number1 + number2}");


//constant fields -cant change or modify and must be used otherwise compile time error
// const double PI = 3.14;
// const double dayDiscount = 0.5;
// const double anotherPi = 3.14;

//arithmetic operators
double numb1 = 10;
double numb2 = 30;
double result1 = numb1 + numb2;
double result2 = numb1 - numb2;
double result3 = numb1 * numb2;
double result4 = numb1 / numb2;

// integer division
int res = 10 / 3;
double resu = 10 / 3.0;
double resul = 10 / (double) 3;
Console.WriteLine(res);
Console.WriteLine(resu);
Console.WriteLine(resul);

//modulus -gives remainder of integer division
int quotient = 7 / 2;
int remainder = 7 % 2;
System.Console.WriteLine($"7//2 = quotient {quotient}, rem {remainder}");

int totalminutes = 150;
int hours = 150 / 60;
int minutes = 150 % 60;
System.Console.WriteLine($"{totalminutes}mins equals {hours}hours and {minutes}minutes.");

int totalmonths = 28;
int years = 28 / 12;
int months = 28 % 12;
System.Console.WriteLine($"{totalmonths}months equals {years}years and {months}months.");

int evenornot = 12 % 2;
int evenorno = 15 % 2;
System.Console.WriteLine(evenornot);
System.Console.WriteLine(evenorno);