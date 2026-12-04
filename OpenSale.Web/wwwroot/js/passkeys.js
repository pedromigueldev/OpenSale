window.passkeys = {
    isSupported: function() {
        return browserSupportsPasskeys;
    },

    // Get passkey creation options from server
    getCreationOptions: async function(antiForgeryToken) {
        const headers = {
            'Content-Type': 'application/json',
            'RequestVerificationToken': antiForgeryToken || ''
        };

        const response = await fetchWithErrorHandling('/Account/PasskeyCreationOptions', {
            method: 'POST',
            headers: headers
        });

        const optionsJson = await response.json();
        return JSON.stringify(optionsJson);
    },

    // Create passkey using WebAuthn API
    create: async function(optionsJson) {
        try {
            const options = JSON.parse(optionsJson);
            
            // Parse creation options from JSON (using the browser's built-in method)
            const publicKeyOptions = PublicKeyCredential.parseCreationOptionsFromJSON(options);
            
            // Create the credential
            const credential = await navigator.credentials.create({
                publicKey: publicKeyOptions
            });
            
            // Convert credential to JSON-serializable format
            return this._credentialToJson(credential);
        } catch (error) {
            console.error('Passkey creation error:', error);
            if (error.name === 'NotAllowedError') {
                throw new Error('A operação foi cancelada ou negada pelo usuário.');
            }
            throw error;
        }
    },

    // Convert credential to JSON
    _credentialToJson: function(credential) {
        return JSON.stringify({
            id: credential.id,
            rawId: this._arrayBufferToBase64(credential.rawId),
            type: credential.type,
            response: {
                clientDataJSON: this._arrayBufferToBase64(credential.response.clientDataJSON),
                attestationObject: this._arrayBufferToBase64(credential.response.attestationObject),
                transports: credential.response.getTransports ? 
                    credential.response.getTransports() : []
            }
        });
    },

    // Helper: ArrayBuffer to Base64
    _arrayBufferToBase64: function(buffer) {
        const bytes = new Uint8Array(buffer);
        let binary = '';
        for (let i = 0; i < bytes.byteLength; i++) {
            binary += String.fromCharCode(bytes[i]);
        }
        return btoa(binary);
    },

    // Helper: Base64 to ArrayBuffer
    _base64ToArrayBuffer: function(base64) {
        const binaryString = atob(base64);
        const bytes = new Uint8Array(binaryString.length);
        for (let i = 0; i < binaryString.length; i++) {
            bytes[i] = binaryString.charCodeAt(i);
        }
        return bytes.buffer;
    }
};

// Check if browser supports passkeys
const browserSupportsPasskeys =
    typeof navigator.credentials !== 'undefined' &&
    typeof window.PublicKeyCredential !== 'undefined' &&
    typeof window.PublicKeyCredential.parseCreationOptionsFromJSON === 'function' &&
    typeof window.PublicKeyCredential.parseRequestOptionsFromJSON === 'function';

// Helper function for fetch with error handling
async function fetchWithErrorHandling(url, options = {}) {
    const response = await fetch(url, {
        credentials: 'include',
        ...options
    });
    if (!response.ok) {
        const text = await response.text();
        console.error(text);
        throw new Error(`The server responded with status ${response.status}.`);
    }
    return response;
}
