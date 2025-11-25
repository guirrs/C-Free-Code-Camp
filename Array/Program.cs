/*

//* Voce pode instanciar uma array usando o new string, deixando dadis vazios a serem preenchidos
string[] fradulentOrderIDs = new string[3];

fradulentOrderIDs[0] = "A123";
fradulentOrderIDs[1] = "B456";
fradulentOrderIDs[2] = "C789";

int[] evenNumbers = new int[5];

for(int i = 1; i < 5; i++)
{
    int m = i *2;
    Console.WriteLine(evenNumbers[m]);
}

//* Tambem eh possivel criar uma array que ja contenha valores dentro dela
string[] fradulentOrders = { "A123", "B456", "C789" };

Console.WriteLine($"First: {fradulentOrders[0]}");
Console.WriteLine($"Second: {fradulentOrders[1]}");
Console.WriteLine($"Third: {fradulentOrders[2]}");

fradulentOrders[0] = "F000";

Console.WriteLine($"Ressign: {fradulentOrders[0]}");

//*Mostra a quantidade de vallores na array
Console.WriteLine($"There are {fradulentOrders.Length} fraudulent orders to process.");

*/
//* EXERCISE

string[] names = {"Roberta", "Robin", "Julio"};
foreach(string name in names)
{
    Console.WriteLine(name);
}

int[] inventory = {200, 450, 700, 175, 250};
int sum = 0;
int bin = 0;

foreach(int items in inventory)
{
   sum += items;
   bin++;
   Console.WriteLine($"Bin {bin} = {items} items (Running total: {sum})");
}

Console.WriteLine($"We have {sum} items in inventory");