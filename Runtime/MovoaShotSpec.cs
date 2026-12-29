using System;
using UnityEngine;

namespace Movoa.Video
{
    /// <summary>
    /// Serializable request payload matching POST /api/v1/videos in the Movoa OpenAPI 3.1 specification.
    /// </summary>
    [Serializable]
    public class MovoaShotSpec
    {
        public string prompt = "";
        public string model = "minimax-h3";
        public int duration = 6;
        public string resolution = "768p";
        public string aspect_ratio = "16:9";
        public bool sound = true;
        public string image_url = "";
        public string end_image_url = "";
        public string audio_mode = "full";
        public bool disable_subtitles = true;

        /// <summary>
        /// Validates required fields before sending to Movoa OpenAPI 3.1.
        /// </summary>
        public bool TryValidate(out string error)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                error = "Prompt cannot be empty.";
                return false;
            }
            if (prompt.Length > 4000)
            {
                error = "Prompt exceeds the 4000-character API limit.";
                return false;
            }
            if (duration < 3 || duration > 30)
            {
                error = "Duration must be between 3 and 30 seconds.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(model))
            {
                error = "Model ID is required (for example: minimax-h3).";
                return false;
            }
            error = string.Empty;
            return true;
        }

        /// <summary>
        /// Serializes to compact JSON omitting empty optional URL fields.
        /// </summary>
        public string ToRequestJson()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("{\"prompt\":").Append(EscapeJson(prompt));
            sb.Append(",\"model\":").Append(EscapeJson(model));
            sb.Append(",\"duration\":").Append(duration);
            if (!string.IsNullOrWhiteSpace(resolution))
                sb.Append(",\"resolution\":").Append(EscapeJson(resolution));
            if (!string.IsNullOrWhiteSpace(aspect_ratio))
                sb.Append(",\"aspect_ratio\":").Append(EscapeJson(aspect_ratio));
            sb.Append(",\"sound\":").Append(sound ? "true" : "false");
            if (!string.IsNullOrWhiteSpace(image_url))
                sb.Append(",\"image_url\":").Append(EscapeJson(image_url));
            if (!string.IsNullOrWhiteSpace(end_image_url))
                sb.Append(",\"end_image_url\":").Append(EscapeJson(end_image_url));
            if (!string.IsNullOrWhiteSpace(audio_mode))
                sb.Append(",\"audio_mode\":").Append(EscapeJson(audio_mode));
            if (model == "minimax-h3")
                sb.Append(",\"disable_subtitles\":").Append(disable_subtitles ? "true" : "false");
            sb.Append("}");
            return sb.ToString();
        }

        /// <summary>
        /// Creates a smooth architectural / real-estate listing walkthrough shot preset.
        /// </summary>
        public static MovoaShotSpec CreateArchVizWalkthrough(
            string roomDescription,
            string startFrameUrl = "",
            string aspectRatio = "16:9",
            int seconds = 6)
        {
            return new MovoaShotSpec
            {
                prompt = "Slow stabilized gimbal dolly through " + roomDescription +
                         ", warm natural daylight across hardwood floors, gentle room ambience, no dialogue.",
                model = "minimax-h3",
                duration = Mathf.Clamp(seconds, 4, 15),
                resolution = "768p",
                aspect_ratio = string.IsNullOrWhiteSpace(aspectRatio) ? "16:9" : aspectRatio,
                sound = true,
                image_url = startFrameUrl ?? string.Empty,
                audio_mode = "ambient_only",
                disable_subtitles = true
            };
        }

        private static string EscapeJson(string value)
        {
            if (value == null) return "\"\"";
            var sb = new System.Text.StringBuilder(value.Length + 2);
            sb.Append('"');
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                            sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else
                            sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }
    }
}
