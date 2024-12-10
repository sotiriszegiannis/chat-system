import { useState, useRef, useEffect } from 'react'
//import teacherAvatar from '../assets/teacher-avatar.jpeg';
import { Canvas, useThree } from "@react-three/fiber";
import { Environment, useTexture } from "@react-three/drei";
import Avatar from './Avatar';
import { SendToApi } from '../services/HttpClient';
enum InteractionState {
	ReadyToStartListening = 0,
	Listening = 1,
	WaitingForResponse = 2,
	ResponseHasBeenReceived = 3,
	ResponseHasBeenPlayed = 4
}
interface AvatarSceneProps {
	audioUrl: string;
	mouthCuesUrl: string;
}
function AvatarScene({ audioUrl, mouthCuesUrl }: AvatarSceneProps) {
	const texture = useTexture('/textures/classroom.jpeg');
	const { viewport } = useThree();
	const aspect = texture.image.width / texture.image.height;
	const planeWidth = viewport.width;
	const planeHeight = planeWidth / aspect;

	return (
		<>
			<color attach="background" args={["#ececec"]} />
			<Avatar groupProps={{ position: [0, -3, 5], scale: 2 }} speech={{audioUrl:audioUrl,mouthCuesUrl:mouthCuesUrl}} />
			<Environment preset="sunset" />
			<mesh>
				<planeGeometry args={[planeWidth, planeHeight]} />
				<meshBasicMaterial map={texture} />
			</mesh>
		</>
	);
}
function Chat() {
	var webApiUrl = import.meta.env.VITE_API_URL;
	var speechResponsesAudioFilesUrl = import.meta.env.VITE_SPEECH_RESPONSES_URL;
	const [showForm, setShowForm] = useState(false);
	const [fileName, setFileName] = useState('');
	const [transcript, setTranscript] = useState('');
	const [error, setError] = useState<string | null>(null);
	const [interimTranscript, setInterimTranscript] = useState('');
	const [lastPlayedFileName, setLastPlayedFileName] = useState('');
	const [interactionState, setInteractionState] = useState(InteractionState.ReadyToStartListening);
	let recognition: any;
	const interactionStateRef = useRef(interactionState);

	useEffect(() => {
		interactionStateRef.current = interactionState;
	}, [interactionState]);
	useEffect(() => {
		if (interactionStateRef.current == InteractionState.WaitingForResponse && fileName !== '') {
			const url = `${speechResponsesAudioFilesUrl}/${fileName}.wav`; // Replace with the URL you want to check
			const interval = setInterval(() => checkUrl(url), 450);

			// Cleanup interval on component unmount
			return () => {
				clearInterval(interval);
			}
		}

	}, [interactionState, fileName]);

	const audioRef = useRef<HTMLAudioElement | null>(null);
	const playAudio = (audioPath: string, onEndcallback: (() => void) | null = null) => {
		if (!audioRef.current) {
			audioRef.current = new Audio(audioPath);
		}
		audioRef.current.play();
		audioRef.current.onended = onEndcallback;
	};
	const checkUrl = (url: string) => {
		if (lastPlayedFileName.trim() == '' || !url.includes(lastPlayedFileName)) {
			fetch(url)
				.then(response => {
					if (response.status === 200) {
						setInteractionState(InteractionState.ResponseHasBeenReceived); // URL exists and returns a 200
						if (audioRef.current) {
							audioRef.current.pause();
							audioRef.current.currentTime = 0; // Reset the time
							audioRef.current = new Audio(`${speechResponsesAudioFilesUrl}/${fileName}.mp3`);
							audioRef.current.onended = () => {
								setInteractionState(InteractionState.ReadyToStartListening);
							}
							audioRef.current.play();
							setLastPlayedFileName(fileName);
						}
					} else if (response.status === 404) {
						// Handle 404 silently without logging to console
						// You can leave this block empty or just return here if needed
						return;
					}
				})
				.catch(() => {
					return;
				});
		}
	};

	if ('webkitSpeechRecognition' in window || 'SpeechRecognition' in window) {
		const SpeechRecognition =
			(window as any).SpeechRecognition || (window as any).webkitSpeechRecognition;
		recognition = new SpeechRecognition();
		recognition.continuous = true;
		recognition.interimResults = true;
		recognition.lang = 'el-GR';

		recognition.onresult = (event: any) => {
			if (interactionStateRef.current == InteractionState.Listening) {
				var _interimTranscript = '';
				for (let i = event.resultIndex; i < event.results.length; i++) {
					const transcriptPart = event.results[i][0].transcript;
					_interimTranscript += transcriptPart;
					console.log(_interimTranscript);
					//if (event.results[i].isFinal) {
					//	setTranscript((prev) => prev + transcriptPart);
					//} else {						
					//	_interimTranscript += transcriptPart;						
					//}
				}
				setInterimTranscript(_interimTranscript);
			}
		};

		recognition.onerror = (event: any) => {
			setError(`Error occurred: ${event.error}`);
		};
	} else {
		setError('Speech Recognition API is not supported in this browser.');
	}
	const playIntroSound = () => {
		playAudio(`${speechResponsesAudioFilesUrl}/init-mic-white-noise.mp3`, () => {
			setInteractionState(InteractionState.ReadyToStartListening);
			setShowForm(true);
		});
	}
	const startListening = () => {
		setTranscript("");
		setInteractionState(InteractionState.Listening);
		recognition.start();
	};

	const stopListening = () => {
		setTranscript(interimTranscript);
		setInteractionState(InteractionState.WaitingForResponse);
		recognition.stop();
		SendToApi({ text: interimTranscript }, `${webApiUrl}\GenerateSpeech`)
			.then((data) => {
				setFileName((data as any).fileName);
				console.log('Response from API:', data);
			})
			.catch((error) => {
				console.error("Error:", error);
			});
	};
	//function SendToApi(text: string) {
	//	// URL of the API
	//	const apiUrl = webApiUrl;

	//	// Send a POST request
	//	fetch(`${apiUrl}?text=${encodeURIComponent(text)}`, {
	//		method: 'POST',
	//		headers: {
	//			'accept': '*/*',
	//			'Content-Type': 'application/json', // Optional, depending on API requirements
	//		},
	//		body: '', // Empty body
	//	})
	//		.then((response) => {
	//			if (!response.ok) {
	//				throw new Error(`HTTP error! Status: ${response.status}`);
	//			}

	//			return response.json(); // Parse the JSON response
	//		})
	//		.then((data) => {
	//			setFileName((data as any).fileName);
	//			console.log('Response from API:', data);
	//		})
	//		.catch((error) => {
	//			console.error('Error during POST request:', error);
	//		});

	//}
	return (
		<>
			<div>
				<button onClick={() => playIntroSound()} style={{ display: !showForm ? 'block' : 'none' }}>
					Εναρξη συνομιλίας
				</button>
				<div style={{ display: showForm ? 'block' : 'none' }}>
					<div style={{
						width: '50vw',
						height: '50vh',
						display: 'flex',
						justifyContent: 'center',
						alignItems: 'center',
						margin: '0', // Remove any default margins
						overflow: 'hidden' // Prevent scrollbars
					}}>
						<div style={{
							width: '50%',
							height: '50%',
							border: '1px solid black',
							display: 'flex', // Optional: Centers content inside this div if needed
							justifyContent: 'center',
							alignItems: 'center'
						}}>
							<Canvas shadows camera={{ position: [0, 0, 8], fov: 42 }}>
								<AvatarScene audioUrl="" mouthCuesUrl=""/>
							</Canvas>
						</div>
					</div>
					{/*<img src={teacherAvatar} style={{ height: '30em', display: 'block' }} />*/}
					{error && <p style={{ color: 'red' }}>{error}</p>}
					<button onClick={startListening} disabled={interactionState != InteractionState.ReadyToStartListening}>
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

export default Chat
