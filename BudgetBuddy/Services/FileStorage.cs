using System.Text.Json;
using BudgetBuddy.Models;

namespace BudgetBuddy.Services;

public class FileStorage
{
    private readonly string _filePath;

    public FileStorage(string filePath)
    {
        _filePath = filePath;
    }

    // Listeyi Json olarak dosyaya yazar.
    public void Save(List<Transaction> transactions)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(transactions, options);
        File.WriteAllText(_filePath, json);
    }

    // Dosyadan okuyup liste döndürür. Dosya yoksa boş liste verir.
    public List<Transaction> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Transaction>();
        }
        try
        {
            string json = File.ReadAllText(_filePath);
            List<Transaction>? result = JsonSerializer.Deserialize<List<Transaction>>(json);
            return result ?? new List<Transaction>();
        }
        catch (JsonException)
        {
            Console.WriteLine("Veri dosyası okunamadı, boş liste ile başlanıyor.");
            return new List<Transaction>();
        }
    }

}
