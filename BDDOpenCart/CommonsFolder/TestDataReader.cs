using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.CommonsFolder
{
    internal class TestDataReader
    {
        public static List<Dictionary<string, string>> LoadTestData(string filePath)
        {
            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json)!;
        }
    }

}
