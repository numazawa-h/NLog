using NCommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NLogTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Log.Init();
            Log.Info("stared");
            Class1 obj1 = new Class1();
            obj1.method1();

            try
            {
                test1();
            }
            catch (Exception ex)
            {
                Log.Error("test", ex);
            }
        }

        public static void test1()
        {
            Log.Trace();
            test2();
        }
        public static void test2()
        {
            Log.Error("test", new Exception("test"));
        }
    }
}
