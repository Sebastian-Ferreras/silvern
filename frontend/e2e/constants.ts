export const API_PORT = 5052;
export const WEB_PORT = 3000;

// localhost y no 127.0.0.1: la API solo permite ese origen por CORS
export const WEB_URL = `http://localhost:${WEB_PORT}`;
export const API_URL = `http://localhost:${API_PORT}`;
