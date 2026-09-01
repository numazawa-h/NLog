using log4net.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCommonUtility;

namespace NLogTest
{
    internal class Class1
    {
        NLog _log = Log.GetLogger();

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
