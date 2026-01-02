namespace Inheritance
{
  public class Animal
  {
    public virtual void Eat()
    {
      Console.WriteLine("Animal is eating food!!");
    }
  }
  public class Cat: Animal
  {
    public override void Eat()
    {
      Console.WriteLine("Cat is eating meat.");
    }
    public void Meow()
    {
      Console.WriteLine("My cat is meowing!!");
    }
  }
  public class Bird: Animal
  {
    public override void Eat()
    {
      Console.WriteLine("Bird is eating seed.");
    }
    public void LayEgg()
    {
      Console.WriteLine("My bird is laying eggs");
    }
  }
  public class Penguin: Bird
  {
    public void Swim()
    {
      Console.WriteLine("My penguin is swimming");
    }
  }
}