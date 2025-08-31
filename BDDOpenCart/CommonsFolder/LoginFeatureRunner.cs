using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDDOpenCart.CommonsFolder
{
    internal class LoginFeatureRunner
    {
        private static List<Dictionary<string, string>> testDataList =
        TestDataReader.LoadTestData("C:\\Users\\LENOVO\\source\\repos\\BDDOpenCart\\BDDOpenCart\\TestData\\TestData.json");

        public static IEnumerable<TestCaseData> JsonData()
        {
            foreach (var data in testDataList)
            {
                yield return new TestCaseData(data);
                    
            }
        }
    }
}
