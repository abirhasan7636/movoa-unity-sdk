# Movoa AI Video SDK for Unity (`ai.movoa.video`)

Unlimited AI video generator with sound: on paid plans the tenth take of a shot costs what the first did, and your first clip is free to make right now. This zero-dependency Unity Package Manager (UPM) SDK connects Unity 2021.3+ projects and the Unity Editor directly to Movoa's OpenAPI 3.1 REST API and hosted Streamable HTTP MCP server for audio-native video generation.

## Architectural Visualization & Real-Estate Tours

Unity teams rendering interior staging stills, exterior elevations, or real-time 3D scene captures can pass starting frames directly to the [AI real estate video generator](https://movoa.ai/video/ai-real-estate-video-generator) workflow to produce smooth 16:9 listing tours and 9:16 social reels with synchronized ambient sound—without watermarks.

- Use `MovoaShotSpec.CreateArchVizWalkthrough(...)` to build stabilized camera-dolly prompts with `audio_mode: "ambient_only"` and `disable_subtitles: true`.
- Open **Window > Movoa > AI Video Studio** inside the Unity Editor to test payloads before triggering `MovoaVideoClient.CreateVideo(...)`.

## Installation via OpenUPM

```bash
openupm add ai.movoa.video
```

Or add the Git URL directly in Unity Package Manager (`Window > Package Manager > + > Add package from git URL`):

```text
https://github.com/abirhasan7636/movoa-unity-sdk.git#v0.1.0
```

## Quick Start (C#)

```csharp
using System.Collections;
using UnityEngine;
using Movoa.Video;

public class RealEstateTourExample : MonoBehaviour
{
    public string apiKey;
    public string startingStillUrl = "https://cdn.example.com/living-room.jpg";

    private IEnumerator Start()
    {
        var client = new MovoaVideoClient(apiKey);
        var spec = MovoaShotSpec.CreateArchVizWalkthrough(
            "sunlit minimalist living room opening to a garden terrace",
            startingStillUrl,
            aspectRatio: "16:9",
            seconds: 6
        );

        yield return client.CreateVideo(
            spec,
            onSuccess: json => Debug.Log("Movoa run created: " + json),
            onError: err => Debug.LogError("Movoa API error: " + err)
        );
    }
}
```

## Supported Endpoints & Models

Create an API key at `https://movoa.ai/settings/apikeys` and inspect live model capabilities via `GET /api/v1/models` (MiniMax H3, Veo 3.1 Fast, Grok Imagine Video 1.5, and Seedance 2.x).

- **OpenAPI 3.1 Specification:** https://movoa.ai/api/v1/openapi.json
- **Hosted Streamable HTTP MCP:** https://movoa.ai/api/mcp
- **Developer Documentation:** https://movoa.ai/docs
- **LLM Discovery Manifest:** https://movoa.ai/llms.txt

## Movoa Studio Workflows

- Home & Generator: https://movoa.ai/
- Plans & Unlimited MiniMax H3: https://movoa.ai/pricing
- Text to Video: https://movoa.ai/video/text-to-video
- Native Audio Video: https://movoa.ai/video/ai-video-with-audio
- Watermark-Free Video: https://movoa.ai/video/no-watermark
- MiniMax H3: https://movoa.ai/video/minimax-h3
- Script to Video: https://movoa.ai/video/script-to-video-ai
- Movie Generator: https://movoa.ai/video/ai-movie-generator
- Storyboard to Video: https://movoa.ai/video/storyboard-to-video-ai
- Animal Video Generator: https://movoa.ai/video/ai-animal-video-generator

## Companion Ecosystem Packages

- Gradle Plugin (`ai.movoa.mcp`): https://plugins.gradle.org/plugin/ai.movoa.mcp
- WebAssembly Component (`movoa:video`): https://wa.dev/movoa:video
- SWI-Prolog Pack (`movoa_video`): https://www.swi-prolog.org/pack/list?p=movoa_video
- Interactive Shot Planner: https://movoa.cohesivity.app/

## License

MIT
