// See https://aka.ms/new-console-template for more information
using Inheritance;

Console.WriteLine("-----------------------------------");
Console.WriteLine("------------Inheritance------------");

var calc = new Calculator(15, 20);
// Console.WriteLine($"Addition result is: {calc.Add()}");
// Console.WriteLine($"Subtraction result is: {calc.Subtract()}");
Console.WriteLine(calc.DoAllOperations());

CalculatorPro calcPro = new CalculatorPro(10, 20);
Console.WriteLine(calcPro.DoAllOperations());

// Console.WriteLine($"Power2 result is: {calcPro.Power2()}");
// Console.WriteLine($"PowerX result is: {calcPro.PowerX()}");
// Console.WriteLine($"Addition result is: {calcPro.Add()}");

Console.WriteLine("-----------------------------------");
// var penguin = new Penguin();
// penguin.Eat();
// penguin.Swim();
// penguin.LayEgg();

var animal = new Animal();
animal.Eat();

var cat = new Cat();
cat.Eat();

var bird = new Bird();
bird.Eat();

var penguin = new Penguin();
penguin.Eat();

Console.WriteLine("-------------------------------------------");
Console.WriteLine("------------BankAccount Example------------");
var bankAccount = new BankAccount(150.0F);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");
bankAccount.Deposit(100);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");
bankAccount.Withdraw(50);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");
bankAccount.Withdraw(300);
Console.WriteLine($"Bank account balance is: {bankAccount.Balance}");
