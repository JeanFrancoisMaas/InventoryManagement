namespace InventoryManagement.Application.Search;

public interface ISearchable
{
    IReadOnlyDictionary<string, string> GetSearchableFields();
}
