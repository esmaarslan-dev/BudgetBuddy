using System.Text;
using BudgetBuddy.Models;

namespace BudgetBuddy.Services;

public class CsvExporter
{
     // Kayıtları CSV dosyasına yazar. Başarılıysa true döner.
     public bool Export(List<Transaction> transactions, string filePath)
    {
        try
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Id;Tarih;Tür;Kategori;Tutar;Açıklama");

            foreach (Transaction t in transactions)
            {
                string typeText = t.Type == TransactionType.Income ? "Gelir" : "Gider";
                string description = Clean(t.Description);
                string category = Clean(t.Category);

                sb.AppendLine($"{t.Id};{t.Date:dd.MM.yyyy};{typeText};{category};{t.Amount:N2};{description}");
            }

            // UTF8 with BOM: Excel Türkçe karakterleri doğru okusun diye 
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
            return true;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"⚠️ Dosya yazılamadı: {ex.Message}");
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"⚠️ Yazma izni yok: {ex.Message}");
            return false;
        }
    }

    // Metin içindeki ; karakterlerini ve satır sonlarını temizler.
    private string Clean(string text)
    {
        return text.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
    }
}







