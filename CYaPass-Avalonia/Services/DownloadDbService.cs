using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Collections.Generic;

namespace CYaPass_Avalonia.Services;

public class DownloadDbService {

   private String MainToken; 
   private String ApiBaseUrl; 
   // For the URI string build to work the GetDataUrl
   // CANNOT have a leading / (slash)
   // If it does, then parts of the URL are stripped off
   private String GetDbUrl = "Cya/GetDb";

   public DownloadDbService(string mainToken, string apiBaseUrl){
      MainToken = mainToken;
      // If you want to set the URL to newlibre.com/LibreStore 
      ApiBaseUrl = apiBaseUrl;
   }

  async public Task<byte[]> GetCyaDb(){
      var http = new HttpClient();

      // Check & insure that last char is a slash (if not, fix) 
      if (ApiBaseUrl.Substring(ApiBaseUrl.Length-1,1) != "/"){
         ApiBaseUrl += "/";
      }

      Uri endpoint = new(new Uri(ApiBaseUrl), GetDbUrl);
      Console.WriteLine($"endpoint: {endpoint}"); 

      using FormUrlEncodedContent formContent = new([
            new KeyValuePair<string, string>("key", MainToken)
        ]);

        using HttpResponseMessage response = await http.PostAsync(
            endpoint,
            formContent,
            CancellationToken.None);
      try{
        response.EnsureSuccessStatusCode();
      }
      catch {
         // null return indicates that the URL or maintoken is incorrect
         return null;
      }

        byte[] fileBytes = await response.Content.ReadAsByteArrayAsync(CancellationToken.None);
        return fileBytes;
   }

}
