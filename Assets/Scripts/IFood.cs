public interface IFood 
{
    FoodType Type { get; }
    bool CanBeEaten { get; }

    int Amount {get;}
    int Eat();
}
