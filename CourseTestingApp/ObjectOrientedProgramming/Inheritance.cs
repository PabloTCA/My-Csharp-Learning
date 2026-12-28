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
        public virtual string Name { get; } = "Some ingredient";
    }

    public class Cheddar : Ingredient
    {
        public override string Name => "Cheddar Cheese";
        public int AgedForMonths { get; }
    }

    public class TomatoSauce : Ingredient
    {
        public override string Name => "Tomato Sauce";
        public int TomatoesIn100Grams { get; }
    }

    public class Mozzarella : Ingredient
    {
        public override string Name => "Mozzarella";
        public bool IsLight { get; }
    }
    
    
}