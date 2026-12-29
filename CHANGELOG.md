# Changelog

All notable changes to `ai.movoa.video` will be documented in this file.

## [0.1.0] - 2026-12-29

### Added
- Zero-dependency Unity C# runtime client (`MovoaVideoClient`) for Movoa OpenAPI 3.1 endpoints (`/api/v1/models`, `/api/v1/credits`, `/api/v1/videos`, `/api/v1/videos/{id}`, `/api/v1/uploads/presign`, `/api/v1/uploads/inline`).
- Serializable request and architectural/real-estate walkthrough preset builder (`MovoaShotSpec`).
- Unity Editor studio panel (`Window > Movoa > AI Video Studio`) for drafting shots, selecting MiniMax H3 / Seedance 2.x / Veo 3.1 Fast / Grok Imagine Video 1.5 parameters, and invoking the REST API or generating Streamable HTTP MCP JSON-RPC payloads.
- NUnit EditMode test suite covering request validation and preset serialization.
