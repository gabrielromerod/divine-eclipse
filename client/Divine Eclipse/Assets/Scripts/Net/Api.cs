using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace DivineEclipse.Net
{
    /// <summary>The HTTP connection to the server. Every call returns the parsed reply or throws <see cref="ApiException"/>.</summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class Api
    {
        public static string Token;

        public static Awaitable<T> Get<T>(string path) => Send<T>(UnityWebRequest.Get(ServerAddress.Http + path));

        public static Awaitable<T> Delete<T>(string path) => Send<T>(UnityWebRequest.Delete(ServerAddress.Http + path));

        public static Awaitable<T> Put<T>(string path, string json)
        {
            var request = new UnityWebRequest(ServerAddress.Http + path, "PUT")
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
            };
            request.SetRequestHeader("Content-Type", "application/json");
            return Send<T>(request);
        }

        public static Awaitable<T> Post<T>(string path, string json = "{}")
        {
            var request = new UnityWebRequest(ServerAddress.Http + path, "POST")
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
            };
            request.SetRequestHeader("Content-Type", "application/json");
            return Send<T>(request);
        }

        static async Awaitable<T> Send<T>(UnityWebRequest request)
        {
            using (request)
            {
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = 15;
                request.redirectLimit = 0;
                if (!string.IsNullOrEmpty(Token)) request.SetRequestHeader("Authorization", "Bearer " + Token);
                try { await request.SendWebRequest(); }
                catch (Exception) when (request.result != UnityWebRequest.Result.Success && request.isDone)
                {
                    // Newer Unity awaiters can throw on HTTP errors. Retain the
                    // error body so protocol codes remain visible to the adapter.
                }
                string body = request.downloadHandler.text;
                if (request.result == UnityWebRequest.Result.ConnectionError)
                    throw new ApiException("NO_CONNECTION", request.error);
                if (request.result != UnityWebRequest.Result.Success) throw Refusal(body, request.error);
                return typeof(T) == typeof(string) ? (T)(object)body : JsonUtility.FromJson<T>(body);
            }
        }

        static ApiException Refusal(string body, string fallback)
        {
            try
            {
                var reply = JsonUtility.FromJson<ErrorReply>(body);
                if (!string.IsNullOrEmpty(reply.code)) return new ApiException(reply.code, reply.message);
            }
            catch (ArgumentException) { }
            return new ApiException("HTTP_ERROR", fallback);
        }
    }
}
