# Chat Bot System for Students

Student-focused chatbot platform with a React web client, an ASP.NET Core API, conversation orchestration, persistence, and multiple text-to-speech providers.

## Solution projects

- `WebApiGateway` - ASP.NET Core API entry point, authentication, sessions, Swagger, EF Core startup, and speech orchestration
- `UserChat` - chat flow, prompt progression, and conversation handling
- `Repository` - EF Core entities, repositories, and migrations
- `Shared` - shared contracts, requests, enums, and interfaces
- `ChatGptClient` - ChatGPT integration used by the chat flow
- `AzureTextToSpeech` - Azure speech generation implementation
- `GoogleTextToSpeech` - Google speech generation implementation
- `TextToSpeech` - .NET 5/UWP speech application
- `Tcp` - TCP communication helpers
- `Playground` - local testing/demo project
- `WebClient` - React frontend included in the solution as an ES project

## Target frameworks

- `.NET 8`
- `.NET Standard 2.0`
- `.NETCore,Version=v5.0`

## Frontend

The frontend is located in `WebClient` and is built with:

- React 18
- TypeScript
- Vite
- Material UI
- React Router
- Three.js / React Three Fiber

Useful commands:

- `npm install`
- `npm run dev`
- `npm run build`
- `npm run lint`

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

- `WebClient/.env.development`
- `WebClient/.env.production`

Important variables:

- `VITE_API_URL`
- `VITE_SPEECH_RESPONSES_URL`

## Backend

Start `WebApiGateway` from the solution for local API development.

The backend uses:

- SQL Server through `ConnectionStrings:DefaultConnection`
- JWT authentication
- session state
- `ChatGptClient` for AI-generated conversation responses and prompt interpretation
- automatic EF Core migrations on startup
- Swagger for API exploration

Configuration files:

- `WebApiGateway/appsettings.json`
  - `SpeechServer.Ip=127.0.0.1`
  - `SpeechServer.Port=9000`
- `WebApiGateway/appsettings.Development.json`
  - `LipSyncOutputDir=C:\Users\sotir\OneDrive\Documents`
- `WebApiGateway/Properties/launchSettings.json`
  - Development HTTPS URL: `https://localhost:7054`

## 3. Text-to-speech service

The `TextToSpeech` UWP project acts as a local TCP server.

Before running locally, provide valid values for settings such as:

- `ConnectionStrings:DefaultConnection`
- `SecretKey`
- `ChatGPTKey`
- `AzureApiKey`
- `AzureRegion`
- `AudioOutputDir`
- `LipSyncOutputDir`

## ChatGPT integration

`ChatGptClient` is the integration layer used by the application to communicate with ChatGPT.

Main functionality provided by the ChatGPT integration:

- generate AI conversation replies during `conversation` prompts in `UserChat`
- return both SSML output and plain text so the response can be spoken and also stored/displayed
- interpret free-form user answers and map them to configured `PossibleAnswers` when a question does not require exact string matching
- summarize conversation history so longer chats can continue with limited memory while keeping key context
- detect when a conversation should end and allow the flow to move to the next configured prompt
- handle prompts in Greek-oriented speech scenarios through SSML generation used by the speech pipeline

How it is used in the solution:

- `WebApiGateway/Program.cs` registers `ChatGptClient.ChatGPTClient` and injects the `ChatGPTKey` plus the selected model
- `UserChat/Conversation.cs` uses it to generate interactive responses, summarize prior discussion, and produce SSML-enabled answers
- `UserChat/Chat.cs` uses it to classify a user's answer against configured possible answers and choose the next prompt path

Current implementation notes:

- the client is implemented in `ChatGptClient/ChatGPTClient.cs`
- the API currently configures the model as `gpt-4o`
- the required secret is provided through the `ChatGPTKey` configuration setting

## Main frontend routes

- `/` - login
- `/chat` - chatbot interaction
- `/chat-history` - conversation history
- `/configuration` - chatbot prompt/unit configuration
- `/settings` - user settings

## Notes

- `Shared` and `Tcp` target `.NET Standard 2.0`
- `TextToSpeech` remains on `.NET 5`
- speech output and lip-sync files are served from the URL configured in `VITE_SPEECH_RESPONSES_URL`

