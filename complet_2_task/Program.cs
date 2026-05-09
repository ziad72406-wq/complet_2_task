int num1 = 0, num2 = 0;
Console.WriteLine("please enter two number?");
string[] nums = Console.ReadLine().Split(",");
num1 = Convert.ToInt32(nums[0]);
num2 = Convert.ToInt32(nums[1]);
int result = 0;
result = num1 + num2;
Console.WriteLine("the result sum = " + result);
result = num1 - num2;
Console.WriteLine("the result sub = " + result);
result = num1 / num2;
Console.WriteLine("the result div = " + result);
result = num1 * num2;
Console.WriteLine("the result mul = " + result);
if (num1 > num2)
{
    Console.WriteLine(num1);
}
else if (num2 > num1)
{
    Console.WriteLine(num2);
}
else
{
    Console.WriteLine("num1 = num2..");
}



Console.WriteLine("========================");



int mark = 0;
int attend = 0;
Console.WriteLine("please enter mark?");
mark = Convert.ToInt32(Console.ReadLine());
if (mark > 100 || mark < 0)
{

    Console.WriteLine($"inviled mark!");
    return;
}
else
{
    Console.WriteLine("valied mark");

}
Console.WriteLine("please enter attend?");
attend = Convert.ToInt32(Console.ReadLine());
if (mark >= 50 && attend <= 10)
{
    Console.WriteLine("succeded.");
}
else if (mark >= 50 && attend > 10)
{
    Console.WriteLine("succeded but weak attend");
}
else
{
    Console.WriteLine("Failed");
}



Console.WriteLine("========================");



int num3 = 0, num4 = 0;
Console.WriteLine("please enter two number?");
string[] num = Console.ReadLine().Split(",");
num3 = Convert.ToInt32(nums[0]);
num4 = Convert.ToInt32(nums[1]);
Console.WriteLine("please enter the operator?");
char opretor=Convert.ToChar( Console.ReadLine());
while (true)
{
    if (opretor=='p')
    {
        break;
    }
    switch (opretor)
    {
        case '+':
            Console.WriteLine($"sum = {num3 + num4}");
            break;
        case '-':
            Console.WriteLine($"sub = {num3 - num4}");
            break;

        case '/':
            Console.WriteLine($"div = {num3 / num4}");
            break;

        case '*':
            Console.WriteLine($"mul = {num3 * num4}");
            break;

        case '%':
            Console.WriteLine($"mod = {num3 % num4}");
            break;

           
       



    }
}

    









