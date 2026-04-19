# Chatbot System for Students

## Overview

This solution combines a React web client, an ASP.NET Core gateway, and a UWP text-to-speech service to produce spoken responses with lip-sync data for a 3D avatar.

At a high level, the system:

1. Captures a student's speech in the browser.
2. Sends the recognized text to the web API.
3. Generates an agent response and forwards SSML over TCP to the local speech service.
4. Produces a `.wav` file and then a lip-sync `.json` file.
5. Plays the audio and animates the avatar in the web client.

## Solution structure

| Project | Type | Purpose |
| --- | --- | --- |
| `webclient` | React + TypeScript + Vite | Browser UI with speech recognition, polling, and 3D avatar rendering. |
| `WebApiGateway` | ASP.NET Core Web API (.NET 8) | Main HTTP API used by the web client. Coordinates chat response generation, speech generation, and lip-sync creation. |
| `TextToSpeech` | UWP app | Local speech service. Listens on TCP, synthesizes SSML to `.wav`, and writes files to the Documents library. |
| `Tcp` | .NET Standard library | Shared TCP client/server infrastructure between the API and speech service. |
| `Shared` | .NET Standard library | Shared request contracts such as `TextToSpeechRequest`. |
| `ChatGptClient` | .NET 8 class library | OpenAI-related client project and response model used by the gateway. |
| `TextToSpeechGateway` | ASP.NET Core Web API (.NET 8) | Secondary gateway project currently containing the default weather controller template. |

## Observed request flow

### 1. Web client

The web client lives under `webclient/src`.

Key behaviors:

- `components/Chat.tsx`
  - Uses the browser Speech Recognition API with `el-GR`.
  - Sends recognized text to `POST {VITE_API_URL}/GenerateSpeech`.
  - Polls for generated `.wav` and `.json` files.
  - Calls `GenerateLipSync` after the audio file becomes available.
- `components/Avatar.tsx`
  - Loads a GLB avatar and FBX animations.
  - Uses Rhubarb-generated mouth cues to drive visemes.
  - Plays the generated speech audio.

Environment files:

- `webclient/.env.development`
  - `VITE_API_URL=https://localhost:7054/TextToSpeech`
  - `VITE_SPEECH_RESPONSES_URL=http://chat-bot-for-students-speech-files`
- `webclient/.env.production`
  - `VITE_API_URL=https://students-chat.org:8082/TextToSpeech`
  - `VITE_SPEECH_RESPONSES_URL=https://students-chat.org:8084`

## 2. Web API gateway

The main backend project is `WebApiGateway`.

Important files:

- `Program.cs`
  - Configures controllers, Swagger, Serilog, CORS, Azure AD authentication, and the TCP client.
  - Reads `SpeechServer:Ip`, `SpeechServer:Port`, and `LipSyncOutputDir` from configuration.
- `Controllers/TextToSpeechController.cs`
  - `POST /TextToSpeech/GenerateSpeech`
    - Accepts `{ text }`
    - Generates a GUID
    - Requests an agent response
    - Sends the SSML payload to the speech service over TCP
    - Returns `{ fileName }`
  - `POST /TextToSpeech/GenerateLipSync`
    - Accepts `{ guid }`
    - Runs Rhubarb Lip Sync against the generated `.wav`
    - Writes `{guid}.json` to the configured lip-sync output directory

Relevant configuration:

- `WebApiGateway/appsettings.json`
  - `SpeechServer.Ip=127.0.0.1`
  - `SpeechServer.Port=9000`
- `WebApiGateway/appsettings.Development.json`
  - `LipSyncOutputDir=C:\Users\sotir\OneDrive\Documents`
- `WebApiGateway/Properties/launchSettings.json`
  - Development HTTPS URL: `https://localhost:7054`

## 3. Text-to-speech service

The `TextToSpeech` UWP project acts as a local TCP server.

Important files:

- `App.xaml.cs`
  - Loads `appSettings.json`
  - Configures dependency injection and Serilog
  - Starts the TCP server when the app launches
- `EndPointsRegistration.cs`
  - Registers the `TextToSpeech` endpoint on the TCP server
- `EndPoints/TextToSpeechEndPointHandler.cs`
  - Receives the request and calls `SpeechGenerator`
- `SpeechGenerator.cs`
  - Uses `Windows.Media.SpeechSynthesis`
  - Selects the `Microsoft Stefanos` voice when available
  - Saves audio as `{guid}.wav` in the Documents library

Speech service configuration:

- `TextToSpeech/appSettings.json`
  - `SpeechServer.Ip=127.0.0.1`
  - `SpeechServer.Port=9000`

## 4. Shared TCP and contracts

- `Tcp/Client.cs` sends serialized `TcpRequest` payloads to the speech service.
- `Tcp/Server.cs` accepts socket connections, deserializes requests, and dispatches to registered endpoint handlers.
- `Shared/Requests/TextToSpeechRequest.cs` defines the shared payload:
  - `Text`
  - `Guid`

## External dependencies and assumptions

The current solution expects the following external pieces to be available:

- .NET 8 SDK for the ASP.NET Core and library projects
- Visual Studio with UWP tooling for the `TextToSpeech` app
- Node.js for the `webclient`
- Rhubarb Lip Sync installed at:
  - `C:\Rhubarb-Lip-Sync-1.13.0\rhubarb`
- Azure AD settings updated in `appsettings.json` if secured API access is required
- Access to a writable Documents folder for generated `.wav` and lip-sync files

## Running locally

A practical local startup order is:

1. Start the `TextToSpeech` UWP app so the TCP server is listening on `127.0.0.1:9000`.
2. Start `WebApiGateway`.
3. Start the web client:
   - `cd webclient`
   - `npm install`
   - `npm run dev`
4. Open the web client in a supported browser and allow microphone access.

## Notes

- The web client still contains the default Vite README under `webclient/README.md`.
- `TextToSpeechGateway` appears to be scaffolded but is not part of the main end-to-end flow described above.
- No automated tests were found in the solution during inspection.
