namespace PetCareManager.Data.Repositories
{

    public static class QueryHelpers
    {
        public static DateTime? ExtractDate(object? value) => value switch
        {
            DateTime dt => dt.Date,
            DateTimeOffset dto => dto.Date,
            string s when DateTime.TryParse(s, out var parsed) => parsed.Date,
            _ => null
        };

    }
}