using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Json;


class DownloadDbService {

   private String MainToken; 
   private String ApiBaseUrl; 
   // For the URI string build to work the GetDataUrl
   // CANNOT have a leading / (slash)
   // If it does, then parts of the URL are stripped off
   private String GetDbUrl = "Cya/GetDb?key=";

   public DownloadDbService(string mainToken, string apiBaseUrl){
      MainToken = mainToken;
      // If you want to set the URL to newlibre.com/LibreStore 
      ApiBaseUrl = apiBaseUrl;
   }

  async public Task<bool> GetCyaDb(){
      var http = new HttpClient();

      // Check & insure that last char is a slash (if not, fix) 
      if (ApiBaseUrl.Substring(ApiBaseUrl.Length-1,1) != "/"){
         ApiBaseUrl += "/";
      }
      var uri = new Uri(ApiBaseUrl);
      Console.WriteLine($"uri: {uri}"); 
      // new Uri() call safely concats URLs considering / etc.      
      string url = $"{new Uri(uri, GetDbUrl)}{MainToken}";
      Console.WriteLine($"url : {url}");
      // Strongly-typed fetch
      var cya = await http.GetFromJsonAsync<string>(url);
      if (cya?.Success ?? false){
         Console.WriteLine($"Success! {cya.CyaBucket.Id}");
         return true;
      }
      
      Console.WriteLine($"Success: {cya?.Success}");
      return true;
   }

}
