# Chat Bot System for Students

This repository contains a student-focused chatbot system with:

- a React + Vite web client
- an ASP.NET Core Web API gateway
- a chat orchestration library
- repository and shared libraries
- text-to-speech providers for Azure, Google, and Windows/UWP scenarios

## Solution structure

- `WebClient` - React frontend for authentication, chat, settings, configuration, and chat history
- `WebApiGateway` - ASP.NET Core API, session handling, authentication, Swagger, EF Core, and speech orchestration
- `UserChat` - conversation flow and prompt progression logic
- `Repository` - EF Core entities, repositories, and migrations
- `Shared` - shared DTOs, enums, requests, and interfaces
- `ChatGptClient` - ChatGPT integration used by the chat flow
- `AzureTextToSpeech` - Azure speech generation implementation
- `GoogleTextToSpeech` - Google speech generation implementation
- `TextToSpeech` - .NET 5/UWP speech application
- `Tcp` - TCP communication helpers used by the speech pipeline
- `Playground` - local experimentation project

## Target frameworks

- `.NET 8`
- `.NET Standard 2.0`
- `.NETCore,Version=v5.0` for the UWP speech project

## Running locally

### Backend

Open `chatbotsystemforstudents.sln` in Visual Studio and start `WebApiGateway`.

The API uses:

- SQL Server via `ConnectionStrings:DefaultConnection`
- session state and JWT authentication
- EF Core migrations on startup
- Swagger UI for endpoint exploration

Configuration is read from:

- `WebApiGateway/appsettings.json`
- `WebApiGateway/appsettings.Development.json`

Before running locally, provide valid values for the required settings such as:

- `ConnectionStrings:DefaultConnection`
- `SecretKey`
- `ChatGPTKey`
- `AzureApiKey`
- `AzureRegion`
- `AudioOutputDir`
- `LipSyncOutputDir`

### Frontend

The frontend lives in `WebClient` and uses Vite.

Common commands:

- `npm install`
- `npm run dev`
- `npm run build`
- `npm run lint`

Environment files:

- `WebClient/.env.development`
- `WebClient/.env.production`

Important variables:

- `VITE_API_URL`
- `VITE_SPEECH_RESPONSES_URL`

## Main frontend routes

- `/` - login page
- `/chat` - voice chat experience with avatar rendering and speech playback
- `/chat-history` - conversation history
- `/configuration` - prompt/unit configuration view
- `/settings` - user settings

## Production note

If the speech application is running through Remote Desktop and the session must remain active after disconnect, use the following script:

@echo off
echo Finding active RDP session...
for /f "tokens=2" %%s in ('query session ^| findstr "rdp-tcp#"') do (
    echo Transferring session ID %%s to console...
    tscon %%s /dest:console
)
echo Session transferred. You can safely close RDP.
