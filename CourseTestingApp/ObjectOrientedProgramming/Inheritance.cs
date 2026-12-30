namespace CourseTestingApp.ObjectOrientedProgramming;

public class Inheritance
{
    public class Pizza
    {
        private List<Ingredient> _ingredients = new List<Ingredient>();
        public void AddIngredient(Ingredient ingredient) => _ingredients.Add(ingredient);
        public string Describe() => $"This is a pizza with {string.Join(", ", _ingredients)}";
    }   
    
    public class Ingredient
    {
        public Ingredient(int priceIfExtraTopping)
        {
            Console.WriteLine("Constructor from Ingredient class");
            PriceIfExtraTopping = priceIfExtraTopping;
        }
        public int PriceIfExtraTopping { get; }
        public virtual string Name { get; } = "Some ingredient";
    }

    public class Cheese : Ingredient
    {
        public Cheese(int priceIfExtraTopping) : base(priceIfExtraTopping)
        {
            Console.WriteLine("Constructor from the Cheese class");
        }
    }

    public class Cheddar : Cheese
    {
        public Cheddar(int priceIfExtraTopping, int agedForMonths) : base(priceIfExtraTopping)
        {
            AgedForMonths = agedForMonths;
            Console.WriteLine("Constructor from the Cheddar class");
        }
        public override string Name => $"{base.Name}, more specifically, a Cheddar cheese aged for {AgedForMonths} months";
        public int AgedForMonths { get; }
    }
    public class Mozzarella : Cheese
    {
        public Mozzarella(int priceIfExtraTopping, bool isLight) : base(priceIfExtraTopping)
        {
            IsLight = isLight;
        }

        public override string Name => "Mozzarella";
        public bool IsLight { get; }
    }
    public class TomatoSauce : Ingredient
    {
        public TomatoSauce(int priceIfExtraTopping, int tomatoesIn100Grams) : base(priceIfExtraTopping)
        {
            TomatoesIn100Grams = tomatoesIn100Grams;
        }

        public override string Name => "Tomato Sauce";
        public int TomatoesIn100Grams { get; }
    }

    
    
}