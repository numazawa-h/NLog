using log4net.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCommonUtility;

namespace NLogTest
{
    public class Class1:IDisposable
    {
        string _name;
        NLog _log = null;

        public Class1()
        {
            _log = Log.GetLogger();
        }
        public Class1(string name)
        {
            _name = name;
            _log = Log.GetLogger(name);
        }

        public void Dispose()
        {
            Log.RemoveLogger(_name);
        }

        public void method1()
        {
            _log.Trace();
            try
            {
                method2();
            }
            catch (Exception ex)
            {
                _log.Error("???", ex);
            }
        }

        private void method2()
        {
            throw new Exception("test exception");
        }
    }
}
