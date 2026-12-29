using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Movoa.Video
{
    /// <summary>
    /// Zero-dependency UnityWebRequest client for the Movoa OpenAPI 3.1 REST API
    /// (https://movoa.ai/api/v1/openapi.json) and hosted Streamable HTTP MCP endpoint
    /// (https://movoa.ai/api/mcp).
    /// </summary>
    public class MovoaVideoClient
    {
        public const string DefaultBaseUrl = "https://movoa.ai";
        public const string DefaultMcpUrl = "https://movoa.ai/api/mcp";

        private readonly string _apiKey;
        private readonly string _baseUrl;

        public MovoaVideoClient(string apiKey, string baseUrl = DefaultBaseUrl)
        {
            _apiKey = apiKey ?? string.Empty;
            _baseUrl = string.IsNullOrWhiteSpace(baseUrl)
                ? DefaultBaseUrl
                : baseUrl.TrimEnd('/');
        }

        public IEnumerator ListModels(Action<string> onSuccess, Action<string> onError)
        {
            using (var req = UnityWebRequest.Get(_baseUrl + "/api/v1/models"))
            {
                ApplyHeaders(req, requireAuth: false);
                yield return req.SendWebRequest();
                HandleResponse(req, onSuccess, onError);
            }
        }

        public IEnumerator GetCredits(Action<string> onSuccess, Action<string> onError)
        {
            using (var req = UnityWebRequest.Get(_baseUrl + "/api/v1/credits"))
            {
                ApplyHeaders(req, requireAuth: true);
                yield return req.SendWebRequest();
                HandleResponse(req, onSuccess, onError);
            }
        }

        public IEnumerator CreateVideo(MovoaShotSpec spec, Action<string> onSuccess, Action<string> onError)
        {
            if (spec == null)
            {
                onError?.Invoke("MovoaShotSpec cannot be null.");
                yield break;
            }
            if (!spec.TryValidate(out string validationError))
            {
                onError?.Invoke(validationError);
                yield break;
            }

            byte[] body = Encoding.UTF8.GetBytes(spec.ToRequestJson());
            using (var req = new UnityWebRequest(_baseUrl + "/api/v1/videos", UnityWebRequest.kHttpVerbPOST))
            {
                req.uploadHandler = new UploadHandlerRaw(body);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                ApplyHeaders(req, requireAuth: true);
                yield return req.SendWebRequest();
                HandleResponse(req, onSuccess, onError);
            }
        }

        public IEnumerator GetVideoStatus(string runId, Action<string> onSuccess, Action<string> onError)
        {
            if (string.IsNullOrWhiteSpace(runId))
            {
                onError?.Invoke("runId is required.");
                yield break;
            }

            string url = _baseUrl + "/api/v1/videos/" + UnityWebRequest.EscapeURL(runId.Trim());
            using (var req = UnityWebRequest.Get(url))
            {
                ApplyHeaders(req, requireAuth: true);
                yield return req.SendWebRequest();
                HandleResponse(req, onSuccess, onError);
            }
        }

        public static string BuildMcpToolsListRequest(int id = 1)
        {
            return "{\"jsonrpc\":\"2.0\",\"id\":" + id + ",\"method\":\"tools/list\",\"params\":{}}";
        }

        private void ApplyHeaders(UnityWebRequest req, bool requireAuth)
        {
            req.SetRequestHeader("Accept", "application/json");
            if (requireAuth && !string.IsNullOrWhiteSpace(_apiKey))
            {
                req.SetRequestHeader("Authorization", "Bearer " + _apiKey.Trim());
            }
        }

        private static void HandleResponse(UnityWebRequest req, Action<string> onSuccess, Action<string> onError)
        {
            if (req.result == UnityWebRequest.Result.Success)
            {
                onSuccess?.Invoke(req.downloadHandler.text);
            }
            else
            {
                string detail = req.downloadHandler != null ? req.downloadHandler.text : string.Empty;
                onError?.Invoke("HTTP " + req.responseCode + " " + req.error +
                                (string.IsNullOrWhiteSpace(detail) ? string.Empty : " | " + detail));
            }
        }
    }
}
