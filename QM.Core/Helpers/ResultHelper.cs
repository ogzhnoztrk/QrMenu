using Microsoft.AspNetCore.Mvc;
using QM.Core.Models;

namespace QM.Core.Helpers
{
    public static class ResultHelper
    {
        /// <summary>
        /// Creates a BadRequestObjectResult containing a Result object with a 400 status code and the specified
        /// message.
        /// </summary>
        /// <param name="message">The error message to include in the response.</param>
        /// <returns>A BadRequestObjectResult with the specified error message.</returns>
        public static IActionResult Result(string message)
        {
            var result = new Result(400, message);
            return new BadRequestObjectResult(result);
        }
        /// <summary>
        /// creates an OkObjectResult containing a Result object with a 200 status code, the specified message,
        /// </summary>
        /// <param name="message"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static IActionResult Result(string message, object data)
        {
            var result = new Result(200, message, data);
            return new OkObjectResult(result);
        }
        /// <summary>
        /// creates an IActionResult based on the provided status code and message.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static IActionResult Result(int code, string message)
        {
            var result = new Result(code, message);

            switch (code)
            {
                case 200:
                    return new OkObjectResult(result);
                case 400:
                    return new BadRequestObjectResult(result);
                default:
                    return new BadRequestObjectResult(result);
            }
        }
        /// <summary>
        /// creates an IActionResult based on the provided status code, message, and data.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static IActionResult Result(int code, string message, object data)
        {
            var result = new Result(code, message, data);

            switch (code)
            {
                case 200:
                    return new OkObjectResult(result);
                case 400:
                    return new BadRequestObjectResult(result);
                default:
                    return new BadRequestObjectResult(result);
            }
        }
    }
}