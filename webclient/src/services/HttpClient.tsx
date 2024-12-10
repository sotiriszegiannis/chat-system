export function SendToApi(request: any, apiUrl: string): Promise<any> {
	return fetch(apiUrl, {
		method: 'POST',
		headers: {
			'accept': '*/*',
			'Content-Type': 'application/json', // Optional, depending on API requirements
		},
		body: JSON.stringify(request), // Convert the request JSON object to a string
	})
	.then((response) => {
		if (!response.ok) {
			throw new Error(`HTTP error! Status: ${response.status}`);
		}
		return response.json(); // Parse the JSON response
	});
}
