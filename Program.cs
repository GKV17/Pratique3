using System;
using System.Collections.Generic;
using System.Linq;

// 1. Enum pour les tailles de pizza
public enum PizzaSize
{
    Small,
    Medium,
    Large,
    ExtraLarge
}

// 2. Structure pour le poids
public readonly struct Weight : IEquatable<Weight>
{
    public int Grams { get; }

    public Weight(int grams) {
        if (grams >= 0)
        {
            Grams = grams;
        }
        else
        {
            throw new ArgumentException("Le poids est negatif");
        }
    } //=> Grams = grams >= 0 ? grams : throw new ArgumentException("Le poids ne peut pas être négatif");

    public override string ToString()=> $"{Grams}g";

    public bool Equals(Weight other)
    {
       return Grams == other.Grams;
    } //=> Grams == other.Grams;
    public override bool Equals(object obj)
    {
        return obj is Weight other && Equals(other);
    } //=> obj is Weight other && Equals(other);
    public override int GetHashCode()
    {
        return Grams.GetHashCode();
    } //=> Grams.GetHashCode();

    public static bool operator ==(Weight left, Weight right)
    {
        return left.Equals(right);
    }
        //=> left.Equals(right);
    public static bool operator !=(Weight left, Weight right)
    {
        return !left.Equals(right);
    } //=> !left.Equals(right);
}

// 3. Classe de base Food
public abstract class Food : IDisposable
{
    public string Name { get; }
    public Weight Weight { get; protected set; }

    protected Food(string name, Weight weight)
    {
        Name = name;
    } //=> (Name, Weight) = (name, weight);

    public void Deconstruct(out string name, out Weight weight)
    {
        name = Name;
        weight = Weight;
    } //=> (name, weight) = (Name, Weight);

    public virtual void Dispose()
    {
        Console.WriteLine($"{Name} a ete ajouter");
    } //=> Console.WriteLine($" {Name} a été jeté");

    public override string ToString()
    {
        return $"{Name} {Weight}";
    } //=> $"{Name} ({Weight})";
}

// 4. Classe Pizza
public class Pizza : Food
{
    private int _slices;
    public int Slices
    {
        get => _slices;
        set => _slices = value >= 0 ? value : throw new ArgumentException("Le nombre de parts ne peut pas être négatif");
    }

    public PizzaSize Size { get; set; }

    public Pizza(string name, Weight weight, int slices, PizzaSize size)
        : base(name, weight) => (Slices, Size) = (slices, size);

    // 5. Méthodes de Pizza
    public void Eat() => Console.WriteLine($" Miam ! {Name} est délicieuse ! Il reste {--Slices} parts.");

    public void Cut(int numberOfSlices = 8) => Slices = numberOfSlices;

    public void Bake() => Console.WriteLine($" {Name} cuit pendant 20 minutes à 220°C");

    public static void RemindAboutPineapples() => Console.WriteLine(" N'OUBLIEZ PAS : Les ananas n'ont pas leur place sur une pizza !");

    public override string ToString() => $"{base.ToString()} - {Size} - {Slices} parts";
}

// 6. Classe Calzone
public class Calzone : Food
{
    public bool IsFolded { get; private set; } = true;

    public Calzone(string name, Weight weight) : base(name, weight) { }

    public void Cut()
    {
        IsFolded = false;
        Console.WriteLine($" {Name} a été coupé en deux");
    }

    public override string ToString() => $"{base.ToString()} - Calzone {(IsFolded ? "plié" : "ouvert")}";
}

// 7. Interface IKitchen
public interface IKitchen
{
    void ShowMenu();
}

// 8. Classe Kitchen
public class Kitchen : IKitchen, IDisposable
{
    private readonly List<Food> _dishes = new();

    public void AddDish(Food food) => _dishes.Add(food);

    public void ShowMenu()
    {
        Console.WriteLine(" MENU DE LA CUISINE ");
        _dishes.ForEach(dish => Console.WriteLine($"  • {dish}"));
    }

    public void Dispose()
    {
        _dishes.Clear();
        Console.WriteLine("Cuisine nettoyée !");
    }
}

// Programme de démonstration
public static class Program
{
    public static void Main()
    {
        using var kitchen = new Kitchen();

        // Création des plats
        var margherita = new Pizza("Margherita", new Weight(400), 8, PizzaSize.Medium);
        var pepperoni = new Pizza("Pepperoni", new Weight(550), 8, PizzaSize.Large);
        var calzone = new Calzone("Calzone Special", new Weight(350));

        // Ajout au menu
        kitchen.AddDish(margherita);
        kitchen.AddDish(pepperoni);
        kitchen.AddDish(calzone);

        // Affichage du menu
        kitchen.ShowMenu();

        Console.WriteLine("\n--- Actions sur les pizzas ---");

        // Utilisation des méthodes
        margherita.Bake();
        margherita.Cut(6);
        margherita.Eat();

        Pizza.RemindAboutPineapples();

        calzone.Cut();

        // Déconstruction
        var (name, weight) = margherita;
        Console.WriteLine($"\nDéconstruction : {name} pèse {weight}");
    }
}