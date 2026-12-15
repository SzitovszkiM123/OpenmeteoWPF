using OpenmeteoWPF.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace OpenmeteoWPF.Service
{
    public class IdokodService
    {
        private static readonly HttpClient Client = new HttpClient();

        public static async Task<Idokod?> GetIdokod(string url)
        {
            return await Client.GetFromJsonAsync<Idokod>(url);
        }
    }
}
