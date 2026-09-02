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
            Class1 obj = new Class1();
            obj.method1();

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
            Class1 obj = new Class1("テスト１");
            obj.method1();
            obj.Dispose();
            test2();
        }
        public static void test2()
        {
            Class1 obj = new Class1("テスト２");
            obj.method1();
            obj.Dispose();
            Log.Error("test", new Exception("test"));
        }
    }
}
