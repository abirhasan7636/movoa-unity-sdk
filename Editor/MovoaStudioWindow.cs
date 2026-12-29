using UnityEditor;
using UnityEngine;

namespace Movoa.Video.Editor
{
    /// <summary>
    /// Unity Editor utility window for composing audio-native AI video prompts and
    /// inspecting Movoa OpenAPI 3.1 JSON payloads directly inside Unity.
    /// </summary>
    public class MovoaStudioWindow : EditorWindow
    {
        private string _roomOrScene = "sunlit coastal living room opening to an ocean balcony";
        private string _imageUrl = "";
        private string _model = "minimax-h3";
        private string _aspectRatio = "16:9";
        private int _duration = 6;
        private bool _sound = true;
        private string _audioMode = "ambient_only";
        private string _previewJson = "";

        [MenuItem("Window/Movoa/AI Video Studio")]
        public static void ShowWindow()
        {
            GetWindow<MovoaStudioWindow>("Movoa AI Video");
        }

        private void OnGUI()
        {
            GUILayout.Label("Movoa OpenAPI 3.1 Shot Builder", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Compose validated POST /api/v1/videos payloads for architectural walkthroughs, " +
                "real-estate listing tours, and game cutscenes with synchronized native audio.",
                MessageType.Info);

            _roomOrScene = EditorGUILayout.TextField("Scene / Room", _roomOrScene);
            _imageUrl = EditorGUILayout.TextField("Start Frame URL (optional)", _imageUrl);
            _model = EditorGUILayout.TextField("Model ID", _model);
            _aspectRatio = EditorGUILayout.TextField("Aspect Ratio", _aspectRatio);
            _duration = EditorGUILayout.IntSlider("Duration (s)", _duration, 4, 15);
            _sound = EditorGUILayout.Toggle("Synchronized Sound", _sound);
            _audioMode = EditorGUILayout.TextField("Audio Mode", _audioMode);

            if (GUILayout.Button("Build ArchViz / Real Estate Payload"))
            {
                var spec = MovoaShotSpec.CreateArchVizWalkthrough(_roomOrScene, _imageUrl, _aspectRatio, _duration);
                spec.model = _model;
                spec.sound = _sound;
                spec.audio_mode = _audioMode;
                if (spec.TryValidate(out string err))
                {
                    _previewJson = spec.ToRequestJson();
                    GUIUtility.systemCopyBuffer = _previewJson;
                }
                else
                {
                    _previewJson = "Validation error: " + err;
                }
            }

            if (!string.IsNullOrEmpty(_previewJson))
            {
                GUILayout.Label("JSON Payload (copied to clipboard):", EditorStyles.miniBoldLabel);
                EditorGUILayout.TextArea(_previewJson, GUILayout.Height(110));
            }
        }
    }
}
