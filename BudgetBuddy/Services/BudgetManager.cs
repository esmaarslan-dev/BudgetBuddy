using System.Text.Json;


namespace BudgetBuddy.Services;

public class BudgetManager
{
    private Dictionary<string, decimal> _limits;
    private readonly string _filePath;

    public BudgetManager(string filePath)
    {
        _filePath = filePath;
        _limits = Load();
    }

    // Kategoriye limit koyar (varsa günceller)
    public void SetLimit(string category, decimal limit)
    {
        _limits[category.Trim()] = limit;
        Save();
    }

    // Kategorinin limitini döndürür. Yoksa false verir.
    public bool TryGetLimit(string category, out decimal limit)
    {
        return _limits.TryGetValue(category.Trim(), out limit);
    }

    // Tüm limitleri döndürür.
    public Dictionary<string, decimal> GetAllLimits()
    {
        return _limits;
    }

    private void Save()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_limits, options);
            File.WriteAllText(_filePath, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"⚠️ Limitler kaydedilemedi: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"⚠️ Dosyaya yazma izni yok: {ex.Message}");
        }
    }
    
    

    

    private Dictionary<string, decimal> Load()
    {
        Dictionary<string, decimal> empty = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        if (!File.Exists(_filePath))
        {
            return empty;
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            var loaded = JsonSerializer.Deserialize<Dictionary<string, decimal>>(json);

            if (loaded == null)
            {
                return empty;
            }

            return new Dictionary<string, decimal>(loaded, StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            return empty;
        }
    }
}





