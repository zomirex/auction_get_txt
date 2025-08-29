using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using auction_get_txt;
using System.Reflection.Metadata;
using System.Text.Json;
using auction_get_txt.DTO.llm;
var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };

client.BaseAddress = new Uri("http://localhost:11434");
foreach (var text in getdata.GEtDATA().Result)
{
    Console.WriteLine("working");
    var payload2 = new
    {
        model = "gpt-oss:20b",
        prompt = $"این متنو خلاصه کن برام و جزعیاتشو بهم بده{text.NoticeText}",
        max_tokens = 2000

    };
    var payload = new
    {
        model = "gpt-oss:20b",
        prompt = $@"
متن زیر را تحلیل کن و JSON استاندارد مشابه قالب زیر بساز. 
اگر متن مربوط به ملک است type=""property"" و اگر مربوط به اموال منقول است type=""movable"" قرار بده.

قالب JSON:
{{
  ""type"": """",
  ""case_info"": {{
    ""court"": """",
    ""branch"": """",
    ""case_number"": """",
    ""execution_number"": """"
  }},
  ""owner_info"": {{
    ""name"": """",
    ""father_name"": """",
    ""national_id"": """"
  }},
  ""property_info"": [
    {{
      ""name"": """",
      ""quantity"": 0,
      ""unit_price"": 0,
      ""total_price"": 0,
      ""details"": """"
    }}
  ],
  ""auction_info"": {{
    ""base_price"": 0,
    ""auction_date"": """",
    ""start_time"": """",
    ""end_time"": """",
    ""auction_platform"": """"
  }}
}}

متن:{text.NoticeText}
",
        max_tokens = 2000
    };

    var response = await client.PostAsJsonAsync("/v1/completions", payload);
    Console.WriteLine(response);
    if (response.IsSuccessStatusCode)
    {
        var rawJson = await response.Content.ReadAsStringAsync();
        Console.WriteLine(rawJson);
        // just  generated text
        using var doc = JsonDocument.Parse(rawJson);
        var text1 = doc.RootElement
                      .GetProperty("choices")[0]
                      .GetProperty("text")
                      .GetString();

        string jsonClean = text1.Trim();


        if (jsonClean.StartsWith("```json"))
            jsonClean = jsonClean.Substring(7); 
        if (jsonClean.EndsWith("```"))
            jsonClean = jsonClean.Substring(0, jsonClean.Length - 3);

        jsonClean = jsonClean.Trim(); // حذف فاصله‌های اضافی

        
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        AuctionNotice notice = JsonSerializer.Deserialize<AuctionNotice>(jsonClean, options);
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("===== Ollama Text =====");
        
        Console.WriteLine(jsonClean);
        Console.WriteLine("===================================");
    }
    else
    {
        Console.WriteLine($"Error: {response.StatusCode}");
    }
    //if (response.IsSuccessStatusCode)
    //{
    //    var result = await response.Content.ReadFromJsonAsync<dynamic>();
    //    Console.OutputEncoding = System.Text.Encoding.UTF8;
    //        Console.WriteLine("Ai text analisse");
    //    Console.WriteLine(result);
    //        Console.WriteLine(string.Join('_',50));
    //}
    //else
    //{
    //    Console.WriteLine($"Error: {response.StatusCode}");
    //}
}
