namespace WhatsNewNET11.Features;

public static class Unions
{
    public static void Do()
    {
        NullHandling();
        Pet pet = new Dog("Rex");

        Console.WriteLine(GetPetName(pet));
        Console.WriteLine(GetDogName((Dog)pet.Value));

        string GetPetName(Pet p) => p switch // produces warning
        {
            Dog d => d.Name,
            Cat c => c.Name,
            // Bird b => b.Name,
        };
        string GetDogName(Dog p) => p.Name;

        var before = GC.GetTotalAllocatedBytes(true);

        for (int i = 0; i < 100_000; i++)
        {
            Pet localPet = new Dog("Rex");
        }

        long allocated = GC.GetTotalAllocatedBytes(true) - before;
        Console.WriteLine($"{nameof(Unions)} allocated: {allocated}");

        before = GC.GetTotalAllocatedBytes(true);

        for (int i = 0; i < 100_000; i++)
        {
            Dog localPet = new Dog("Rex");
        }

        allocated = GC.GetTotalAllocatedBytes(true) - before;
        Console.WriteLine($"{nameof(Unions)} allocated: {allocated}");

        static int Get() => 42;

        ValueSource src1 = 42;
        // Cannot convert lambda expression to type 'Unions.ValueSource' because it is not a delegate typeCS1660
        // ValueSource src2 = () => 42;
        ValueSource src2 = new(() => 42);
        
        // Cannot convert method group 'Get' to non-delegate type 'Unions.ValueSource'. 
        // ValueSource src3 = Get;
        ValueSource src3 = new(Get);
    }

    public record struct Cat(string Name);
    public record struct Dog(string Name);
    public record struct Bird(string Name);

    public union Pet(Cat, Dog, Bird);

    public union ValueSource(int, Func<int>);

    static void NullHandling()
    {
        Pet pet = default;
        var description = pet switch
        {
            Dog d => d.Name,
            Cat c => c.Name,
            Bird b => b.Name,
            // does not require null arm, but will throw 
            // null => "no pet",
        };
        Console.WriteLine(description); // output: no pet
        Console.WriteLine(pet.Value is null); // output: True
    }
}
