namespace Application.Helpers.GenerateJwt;

// Tasodifiy son yaratish uchun helper
public static class RandomGenerator
{
    // Berilgan oraliqda tasodifiy son qaytarish
    public static int GenerateInteger(int min, int max)
    {
        return new Random().Next(min, max);
    }
}
