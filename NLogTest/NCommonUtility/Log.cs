using log4net.Core;
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
[assembly: log4net.Config.XmlConfigurator(Watch = true, ConfigFile = "./log4net.xml")]

namespace NCommonUtility
{
    /// <summary>
    /// log4net拡張クラス
    /// </summary>
    /// <remarks>
    /// 0.assembly定義
    /// 　assemblyの定義をしているのでxmlファイル名を変更するためにはこのソースの変更が必要。
    /// 1.グローバルログ
    ///   プログラム開始時に Log.Init()を実行することで、どこからでもログ出力できる。
    ///   ex) Log.Info(),Log.Debug()
    /// 2.引数なしのGetLogger()
    ///   Log.GetLogger()でlog4netでの定番コーディングである以下を代替できる。
    ///   LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)
    /// 3.Traceレベルの追加
    /// 　引数なしでTrace()を呼ぶと、呼び出し元のメソッド名と行位置がTraceレベルで出力される。
    /// </remarks>
    public class Log
    {
        // グローバルログ
        static private NLog _logger = null;

        private static readonly Type _thisDeclaringType = typeof(Log);

        static public void Init()
        {
            _logger = new NLog(log4net.LogManager.GetLogger("root").Logger);
        }

        static public NLog GetLogger()
        {
            StackFrame frame = new StackFrame(1, false);
            var method = frame.GetMethod();
            return new NLog(log4net.LogManager.GetLogger(method.DeclaringType).Logger);
        }

        static public void Info(string message)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Info, message, null);
        }

        static public void Debug(string message)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Debug, message, null);
        }
        static public void Warn(string message)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Warn, message, null);
        }
        static public void Warn(string message, Exception exception)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Warn, message, exception);
        }
        static public void Error(string message)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Error, message, null);
        }
        static public void Error(string message, Exception exception)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Error, message, exception);
        }
        static public void Fatal(string message)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Fatal, message, null);
        }
        static public void Fatal(string message, Exception exception)
        {
            _logger.Logger.Log(_thisDeclaringType, Level.Fatal, message, exception);
        }
        static public void Trace([CallerMemberName] string callerMethodName = null, [CallerLineNumber] int line = -1)
        {
            if (_logger.Logger.IsEnabledFor(Level.Trace))
            {
                if (callerMethodName != null)
                {
                    _logger.Logger.Log(_thisDeclaringType, Level.Trace, $"----- Call '{callerMethodName}' at line {line}", null);
                }
            }
        }
    }

    public class NLog : LogImpl
    {
        private static readonly Type _thisDeclaringType = typeof(NLog);

        public NLog(ILogger logger) : base(logger)
        {
        }

        public void Trace([CallerMemberName] string callerMethodName = null, [CallerLineNumber] int line = -1)
        {
            if (Logger.IsEnabledFor(Level.Trace))
            {
                if (callerMethodName != null)
                {
                    Logger.Log(_thisDeclaringType, Level.Trace, $"----- Call '{callerMethodName}' at line {line}", null);
                }
            }
        }
    }
}
