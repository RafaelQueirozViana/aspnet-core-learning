public static class ShirtsRepository
{
    private static readonly List<ShirtResponseDto> _shirtsList = [
      new(1, "Nike", "Black", 40, "Male", 29.99m),
      new(2, "Adidas", "White", 38, "Female", 34.50m),
      new(3, "Zara", "Navy Blue", 42, "Male", 49.90m)
    ];

    private static int FindIndexById(int id)
    {
        return _shirtsList.FindIndex(shirt => shirt.ShirtId == id);
    }


    public static List<ShirtResponseDto> GetShirts()
    {
        return _shirtsList;
    }

    public static ShirtResponseDto? GetShirtById(int id)
    {
        return _shirtsList.FirstOrDefault(shirt => shirt.ShirtId == id);
    }

    public static void AddShirt(ShirtResponseDto shirtToAdd)
    {
        int maxId = _shirtsList.Max(shirt => shirt.ShirtId);

        ShirtResponseDto treatedShirt = shirtToAdd with {ShirtId = maxId+ 1};

        _shirtsList.Add(treatedShirt);
    }

    public static void UpdateShirt(ShirtResponseDto shirtToUpdate)
    {
        int index = FindIndexById(shirtToUpdate.ShirtId);
        _shirtsList[index] = shirtToUpdate;
    }

    public static void DeleteShirt(int id)
    {
        int index = FindIndexById(id);
        _shirtsList.RemoveAt(index);
    }

     public static bool ShirtExists(int id)
    {
        return _shirtsList.Any(shirt => shirt.ShirtId == id);
    }

}