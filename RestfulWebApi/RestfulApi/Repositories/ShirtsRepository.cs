using System.Data.SqlTypes;

public static class ShirtsRepository
{
    private static List<ShirtResponseDto> ShirtsList = [
      new(1, "Nike", "Black", 40, "Male", 29.99m),
      new(2, "Adidas", "White", 38, "Female", 34.50m),
      new(3, "Zara", "Navy Blue", 42, "Male", 49.90m)
    ];

    public static bool ShirtExists(int id)
    {
        return ShirtsList.Any(shirt => shirt.ShirtId == id);
    }

    public static ShirtResponseDto? GetShirtById(int id)
    {
        return ShirtsList.FirstOrDefault(shirt => shirt.ShirtId == id);
    }

    public static int FindIndex(int id)
    {
        return ShirtsList.FindIndex(shirt => shirt.ShirtId == id);
    }




}