using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM.Core.Models
{
    /// <summary>
    /// Sonuç modelidir. API'den dönen sonuçları temsil eder.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Result<T>
    {
        public Result()
        {

        }
        public Result(int _code, string _message)
        {
            code = _code;
            message = _message;

        }
        public Result(int _code, string _message, T? _data)
        {
            code = _code;
            message = _message;
            data = _data;
        }
        public int code { get; set; }
        public string message { get; set; }
        public DateTime time { get; private set; } = DateTime.Now;
        public T? data { get; set; }
    }

    /// <summary>
    /// Sonucunu bilmediğimiz veya generic olmayan durumlarda kullanılır.
    /// </summary>
    public class Result : Result<object>
    {
        public Result() : base() { }

        public Result(int statusCode, string message) : base(statusCode, message)
        {
        }
        public Result(int statusCode, string message, object? data) : base(statusCode, message, data)
        {
        }
        public Result(int statusCode, string message, DateTime Time, object? data) : base(statusCode, message, data)
        {
        }
    }


    public class ResultUnkonown : Result
    {
        public ResultUnkonown(string _message) : base(417, _message) { }
        public ResultUnkonown(string _message, object _data) : base(417, _message, _data) { }


    }






}