# WebClient

Frontend for the student chatbot system.

It is built with:

- React 18
- TypeScript
- Vite
- Material UI
- React Router
- Three.js / React Three Fiber for the avatar scene

## Features

- authentication flow
- protected routes
- voice chat page with avatar rendering
- chat history page
- configuration page for chat units
- settings page

## Available scripts

- `npm run dev` - starts the Vite dev server
- `npm run build` - creates a production build
- `npm run preview` - previews the production build locally
- `npm run lint` - runs ESLint

## Environment variables

Development values are stored in `.env.development` and production values in `.env.production`.

Required variables:

- `VITE_API_URL` - base URL for the backend API
- `VITE_SPEECH_RESPONSES_URL` - base URL for generated audio and lip-sync files
- `VITE_ENV` - current environment label

## Local development

1. Install dependencies with `npm install`.
2. Make sure the backend API is running.
3. Verify the environment variables point to the correct API and speech file hosts.
4. Start the app with `npm run dev`.

## Routes

- `/` - login
- `/chat` - chatbot interaction
- `/chat-history` - conversation history
- `/configuration` - chatbot prompt/unit configuration
- `/settings` - user settings
