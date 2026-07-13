using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using QM.Core.Models;

namespace QM.Core.Services
{
    public static class HttpService
    {
        public static string ApiLink { get; set; } /*= "http://localhost:6875/api";*/

        //Api linkini endpoint kısmına kadar oluşturur
        public static string _apiLinkGenerate(string ip, bool useSsl, int port, string startpath = "api"/*, string endpoint = ""*/)
        {
            string link;
            if ( port != 0)
                link = string.Format("{0}://{1}:{2}/{3}", (object)(useSsl ? "https" : "http"), (object)ip, (object)port, (object)startpath/*, (object)endpoint*/);
            else
                link = string.Format("{0}://{1}/{2}", (object)(useSsl ? "https" : "http"), (object)ip, (object)startpath/*, (object)endpoint*/);


            ApiLink = link;
            return link;
        }

        public static Result Request(string? token, HttpType type, string endpoint)
        {
            return Request<object>(token, type, endpoint, null);
        }

        public static Result Request<TRequest>(string? token, HttpType type, string endpoint, TRequest? body)
        {
            Result response;

            try
            {
                var requestLink = string.Format("{0}/{1}", ApiLink, endpoint);

                var client = new HttpClient
                {
                    BaseAddress = new Uri(requestLink),
                    MaxResponseContentBufferSize = Int32.MaxValue
                };
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                }

                string bodystr = JsonConvert.SerializeObject(body);

                Task<HttpResponseMessage> task;
                switch (type)
                {

                    case HttpType.Post:

                        //utf8 ve media type eklendi
                        task = client.PostAsync(requestLink, content: new StringContent(bodystr, Encoding.UTF8, "application/json"));
                        break;
                    case HttpType.Put:
                        //utf8 ve media type eklendi
                        task = client.PutAsync(requestLink, content: new StringContent(bodystr, Encoding.UTF8, "application/json"));
                        break;
                    case HttpType.Delete:
                        task = client.DeleteAsync(requestLink);
                        break;
                    default:
                        task = client.GetAsync(requestLink);
                        break;
                }

                task.Wait();

                using (HttpResponseMessage _response = task.Result)
                {
                    Task<string> taskResponse = _response.Content.ReadAsStringAsync();
                    taskResponse.Wait();
                    try
                    {
                        response = JsonConvert.DeserializeObject<Result>(taskResponse.Result);
                        if (!(response is Result))
                        {
                            response = new Result((int)_response.StatusCode, taskResponse.Result);
                        }
                    }
                    catch
                    {
                        response = new Result((int)_response.StatusCode, taskResponse.Result);
                    }
                }
            }
            catch (Exception ex)
            {
                //response = new Result<TResponse>(400, ex.Message);
                response = new ResultUnkonown(ex.Message);
            }

            return response;
        }


        //    public static Result RequestWithFile<TRequest>(string? token, HttpType type, string endpoint, TRequest body)
        //    {
        //        Result response;

        //        try
        //        {
        //            var requestLink = string.Format("{0}/{1}", ApiLink, endpoint);

        //            using var client = new HttpClient
        //            {
        //                BaseAddress = new Uri(requestLink),
        //                MaxResponseContentBufferSize = Int32.MaxValue
        //            };

        //            if (!string.IsNullOrEmpty(token))
        //            {
        //                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
        //            }

        //            using var content = new MultipartFormDataContent();

        //            // Model içindeki tüm property'leri dolaş 
        //            foreach (var prop in typeof(TRequest).GetProperties())
        //            {
        //                var value = prop.GetValue(body);
        //                if (value == null) continue;

        //                // Eğer IFormFile ise
        //                if (value is IFormFile file)
        //                {
        //                    var streamContent = new StreamContent(file.OpenReadStream());
        //                    streamContent.Headers.ContentType =
        //                        new MediaTypeHeaderValue(file.ContentType);

        //                    content.Add(streamContent, prop.Name, file.FileName);
        //                }
        //                else
        //                {
        //                    content.Add(new StringContent(value.ToString()), prop.Name);
        //                }
        //            }

        //            Task<HttpResponseMessage> task;
        //            switch (type)
        //            {

        //                case HttpType.Post:

        //                    //utf8 ve media type eklendi
        //                     task = client.PostAsync(requestLink, content);
        //                    break;
        //                case HttpType.Put:
        //                    //utf8 ve media type eklendi
        //                     task = client.PutAsync(requestLink, content);
        //                    break;
        //                default:
        //                    task = client.PostAsync(requestLink, content);
        //                    break;

        //            }
        //            task.Wait();

        //            using (HttpResponseMessage _response = task.Result)
        //            {
        //                var taskResponse = _response.Content.ReadAsStringAsync();
        //                taskResponse.Wait();

        //                try
        //                {
        //                    response = JsonConvert.DeserializeObject<Result>(taskResponse.Result);

        //                    if (response == null)
        //                        response = new Result((int)_response.StatusCode, taskResponse.Result);
        //                }
        //                catch
        //                {
        //                    response = new Result((int)_response.StatusCode, taskResponse.Result);
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            response = new ResultUnkonown(ex.Message);
        //        }

        //        return response;
        //    }
        //}

        public static Result RequestWithFile<TRequest>(
    string? token,
    HttpType type,
    string endpoint,
    TRequest body)
        {
            try
            {
                var requestLink = $"{ApiLink}/{endpoint}";
                using var client = new HttpClient();

                if (!string.IsNullOrEmpty(token))
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);

                using var content = new MultipartFormDataContent();

                foreach (var prop in typeof(TRequest).GetProperties())
                {
                    var value = prop.GetValue(body);
                    if (value == null) continue;

                    if (value is IFormFile file)
                    {
                        var streamContent = new StreamContent(file.OpenReadStream());
                        streamContent.Headers.ContentType =
                            new MediaTypeHeaderValue(file.ContentType);

                        content.Add(streamContent, prop.Name, file.FileName);
                    }
                    else
                    {
                        content.Add(new StringContent(value.ToString()), prop.Name);
                    }
                }

                HttpResponseMessage responseMessage =
                    type == HttpType.Put
                    ? client.PutAsync(requestLink, content).Result
                    : client.PostAsync(requestLink, content).Result;

                var responseText =
                     responseMessage.Content.ReadAsStringAsync().Result;

                return JsonConvert.DeserializeObject<Result>(responseText)
                       ?? new Result((int)responseMessage.StatusCode, responseText);
            }
            catch (Exception ex)
            {
                return new ResultUnkonown(ex.ToString());
            }
        }

    }
    /// <summary>
    /// Http istek tipi
    /// </summary>
    /// <example>Get, Post, Put, Delete</example>
    public enum HttpType
    {
        Get,
        Post,
        Put,
        Delete
    }
}
