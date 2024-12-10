import { Environment, OrbitControls, useTexture, Html } from "@react-three/drei";
import { Avatar } from "./Avatar";
import { useThree } from "@react-three/fiber";
import React from 'react'

export const Experience = () => {
	const texture = useTexture('/textures/classroom.jpeg');
	const aspect = texture.image.width / texture.image.height;
	const viewport = useThree((state) => state.viewport);
	const planeWidth = viewport.width;
	const planeHeight = planeWidth / aspect;
	const playAudio = () => {
		new Audio('/audio/init-mic-white-noise.mp3').play();
	}
	return (
		<>
			<Html>
				<button onClick={playAudio} style={{ position: 'absolute', top: 10, left: 10 }}>
					Start init-mic-white-noise
				</button>
			</Html>
			<OrbitControls />
			<Avatar position={[0, -3, 5]} scale={2} />
			<Environment preset="sunset" />
			<mesh>
				<planeGeometry args={[planeWidth, planeHeight]} />
				<meshBasicMaterial map={texture} />
			</mesh>
		</>
	);
};
