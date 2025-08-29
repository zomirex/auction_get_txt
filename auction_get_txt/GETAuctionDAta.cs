using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using auction_get_txt.DTO.site;
namespace auction_get_txt
{






    class getdata
    {

        public static async Task<List<Notice>> GEtDATA(int pageSize = 5)
        {
            var result = new List<Notice>();    
            int DataCount = 10;
            var url = "https://agahi.adliran.ir/Notice/Home/GetAllAdvertising";
            for (int i = 1; i * pageSize < DataCount; i++)
            {
                using (HttpClient client = new HttpClient())
                {
                    // هدر Accept
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("text/plain"));
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("*/*"));

                    // User-Agent برای جلوگیری از بلاک شدن
                    client.DefaultRequestHeaders.Add("User-Agent", "C# App");

                    //pageSize تعداد داده توی صفحه
                    //1000 رو نداد  احتمالا validation دارن یا سروراشون ریده
                    var jsonBody = $@"{{
                    ""pageNumber"": 1,
                    ""pageSize"": ""{pageSize}"",   
                    ""advertisingSearchCriteria"": {{
                        ""NoticedDocNo"": """",
                        ""NoticedDocCaseNo"": """",
                        ""AdvertisingType"": 2,
                        ""SubjectType"": """",
                        ""IssuerUnitName"": """",
                        ""IssuerUnitId"": ""E746FCD7BBAB421699778C3C2A0D6C28"",
                        ""CreateDateFrom"": ""1404/05/07"",
                        ""CreateDateTo"": ""1404/06/06"",
                        ""CategoryIdToBeFilter"": """",
                        ""NationalityType"": 1
                    }}
                }}";

                    var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                    Console.OutputEncoding = Encoding.UTF8;
                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        var options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };

                        var root = JsonSerializer.Deserialize<Root>(json, options);

                        if (root?.DocumentList != null)
                        {
                            
                            foreach (var notice in root.DocumentList)
                            {
                                Console.WriteLine("DocNo: " + notice.NoticedDocNo);
                                Console.WriteLine("CaseNo: " + notice.NoticedDocCaseNo);
                                Console.WriteLine("Subject: " + notice.SubjectType);

                                string plainText = HtmlCleaner.CleanHtml(notice.NoticeText);
                                notice.NoticeText = plainText;
                                Console.WriteLine("NoticeText: " + plainText);
                                result.Add(notice);
                                Console.WriteLine(string.Join('-', 50));
                            }

                        }
                        else
                        {
                            Console.WriteLine("fuck");
                        }
                        
                    }
                    else
                    {
                        Console.WriteLine(response.StatusCode);
                        
                    }
                }
                
            }
            return result;
        }
    }



}





