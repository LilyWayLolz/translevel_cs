using System.Runtime.InteropServices;

double trans_level = 0;
string trans_before = "";
string beat = "";
double hours = 0;
string one_hundred = "";

Console.WriteLine("Are you trans?(yes/no): ");
string trans = Console.ReadLine().ToLower();
Console.WriteLine("Have you played Celeste?(yes/no) ");
string played = Console.ReadLine().ToLower();

if (trans == "yes")
{
    trans_level += 1.0;
}

if (played == "yes" && trans == "yes")
{
    trans_level += 1.0;
    Console.WriteLine("Were you trans before playing Celeste?(yes/no) ");
    trans_before = Console.ReadLine().ToLower();
    if (trans_before == "yes")
    {
        trans_level += 1.0;
    }
}

if (trans == "yes" && played == "yes")
{
    Console.WriteLine("Have you beat Celeste?(yes/no)");
    beat = Console.ReadLine().ToLower();
    if (beat == "yes" && trans == "yes")
    {
        trans_level += 20.0;
    }
    else if (beat == "yes" && trans != "yes")
    {
        trans_level += 1.0;
    }
}

if (played == "yes" && trans == "yes")
{
    Console.WriteLine("How many hours do you have on Celeste?");
    hours = Convert.ToDouble((Console.ReadLine()));
    trans_level += hours * 0.1;
}

if (played == "yes" && trans == "yes" && beat == "yes")
{
    Console.WriteLine("Have you 100 percented Celeste?");
    one_hundred = Console.ReadLine().ToLower();
    if (one_hundred == "yes")
    {
        trans_level += 100.0;
    }
}

if (trans_before == "yes")
{
    trans_level *= trans_level;
}

Console.WriteLine($"Your trans level is {trans_level}");
