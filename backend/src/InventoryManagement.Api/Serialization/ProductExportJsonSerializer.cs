using System.Text;
using System.Text.Json;
using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Api.Serialization;

public static class ProductExportJsonSerializer
{
    public static string Serialize(IEnumerable<ProductExportDto> products)
    {
        var sb = new StringBuilder();
        sb.AppendLine("{");
        sb.AppendLine("  \"exportVersion\": 1,");
        sb.AppendLine("  \"generatedAt\": \"" + DateTime.UtcNow.ToString("O") + "\",");
        sb.Append("  \"products\": [");

        var list = products.ToList();
        for (var i = 0; i < list.Count; i++)
        {
            var p = list[i];
            sb.AppendLine();
            sb.Append("    {");
            sb.Append($"\"id\":\"{p.Id}\",");
            sb.Append($"\"name\":{JsonSerializer.Serialize(p.Name)},");
            sb.Append($"\"sku\":{JsonSerializer.Serialize(p.Sku)},");
            sb.Append($"\"price\":{p.Price:F2},");
            sb.Append($"\"qty\":{p.Quantity},");
            sb.Append($"\"category\":{JsonSerializer.Serialize(p.CategoryName)}");
            sb.Append('}');
            if (i < list.Count - 1)
            {
                sb.Append(',');
            }
        }

        sb.AppendLine();
        sb.AppendLine("  ]");
        sb.Append('}');
        return sb.ToString();
    }
}
