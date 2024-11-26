import { useState, useRef, useEffect } from 'react'
import './App.css'

function App() {
	enum InteractionState {
		ReadyToStartListening,
		Listening,
		WaitingForResponse,
		ResponseHasBeenPlayed
	}
	//const [isListening, setIsListening] = useState(false);
	const [showForm, setShowForm] = useState(false);
	const [fileName, setFileName] = useState('');
	const [transcript, setTranscript] = useState('');
	const [error, setError] = useState<string | null>(null);
	const [isUrlAvailable, setIsUrlAvailable] = useState(false);
	const [micIsInitialized, setMicIsInitialized] = useState(false);
	const [interactionState, setInteractionState] = useState(InteractionState.ReadyToStartListening);
	setInteractionState(InteractionState.ReadyToStartListening);
	let recognition: any;
	const audioRef = useRef<HTMLAudioElement | null>(null);
	const playAudio = (audioPath: string, onEndcallback: (() => void) | null = null) => {
		if (!audioRef.current) {
			audioRef.current = new Audio(audioPath);
		}
		audioRef.current.play();
		audioRef.current.onended = onEndcallback;
	};
	const checkUrl = (url: string) => {
		fetch(url)
			.then(response => {
				if (response.status === 200) {
					setIsUrlAvailable(true); // URL exists and returns a 200
					if (audioRef.current) {
						audioRef.current.pause();
						audioRef.current.currentTime = 0; // Reset the time
						audioRef.current = new Audio(`http://chat-bot-for-students-speech-files/${fileName}.mp3`);
						audioRef.current.onended = () => setRespondHasBeenPlayed(true);
						audioRef.current.play();
						setFileName('');
					}
				} else if (response.status === 404) {
					// Handle 404 silently without logging to console
					// You can leave this block empty or just return here if needed
					return;
				}
			})
			.catch(() => {
				setIsUrlAvailable(false); // Handle any network errors
				return;
			});
	};
	useEffect(() => {
		if(fileName === '') return;
		const url = `http://chat-bot-for-students-speech-files/${fileName}.mp3`; // Replace with the URL you want to check
		const interval = setInterval(() => checkUrl(url), 450);

		// Cleanup interval on component unmount
		return () => {
			clearInterval(interval);
		}
	}, [fileName]);

	useEffect(() => {
		if (isUrlAvailable) {
			playAudio('');
		}
	}, [isUrlAvailable]);

	if ('webkitSpeechRecognition' in window || 'SpeechRecognition' in window) {
		const SpeechRecognition =
			(window as any).SpeechRecognition || (window as any).webkitSpeechRecognition;
		recognition = new SpeechRecognition();
		recognition.continuous = true;
		recognition.interimResults = true;
		recognition.lang = 'el-GR';

		recognition.onresult = (event: any) => {
			let interimTranscript = '';
			for (let i = event.resultIndex; i < event.results.length; i++) {
				const transcriptPart = event.results[i][0].transcript;
				if (event.results[i].isFinal) {
					setTranscript((prev) => prev + transcriptPart);
				} else {
					interimTranscript += transcriptPart;
					setTranscript(transcriptPart)
				}
			}
		};

		recognition.onerror = (event: any) => {
			setError(`Error occurred: ${event.error}`);
		};
	} else {
		setError('Speech Recognition API is not supported in this browser.');
	}

	const startListening = () => {
		if (!micIsInitialized) {
			playAudio('http://chat-bot-for-students-speech-files/init-mic-white-noise.mp3');
			setMicIsInitialized(true);
		}
		setIsListening(true);
		recognition.start();
	};
	const playIntroSound = () => {
		playAudio('http://chat-bot-for-students-speech-files/init-mic-white-noise.mp3', () => {
			setMicIsInitialized(true);
			setShowForm(true);
		});		
	}
	const stopListening = () => {
		setIsListening(false);
		setRespondHasBeenPlayed(false);
		SendToApi(transcript);
		recognition.stop();
		setTranscript("");
	};
	function SendToApi(text: string) {
		// URL of the API
		const apiUrl = 'https://localhost:7054/TextToSpeech';

		// Send a POST request
		fetch(`${apiUrl}?text=${encodeURIComponent(text)}`, {
			method: 'POST',
			headers: {
				'accept': '*/*',
				'Content-Type': 'application/json', // Optional, depending on API requirements
			},
			body: '', // Empty body
		})
		.then((response) => {
			if (!response.ok) {
				throw new Error(`HTTP error! Status: ${response.status}`);
			}

			return response.json(); // Parse the JSON response
		})
		.then((data) => {
			setFileName((data as any).fileName);
			console.log('Response from API:', data);
		})
		.catch((error) => {
			console.error('Error during POST request:', error);
		});

	}
	return (
		<>
			<div>
				<button onClick={() => playIntroSound()} style={{ display: !showForm ? 'block' : 'none' }}>
					Εναρξη συνομιλίας
				</button>
				<div style={{ display: showForm ? 'block' : 'none' }}>
					<h1>Chat bot for students</h1>
					{error && <p style={{ color: 'red' }}>{error}</p>}
					<button onClick={startListening} disabled={interactionState==InteractionState.ReadyToStartListening}>
						Start Listening
					</button>
					<button onClick={stopListening} disabled={interactionState != InteractionState.Listening}>
						Stop Listening
					</button>
					<h2>Transcript:</h2>
					<p>{transcript}</p>
				</div>
			</div>
		</>
	)
}

export default App
