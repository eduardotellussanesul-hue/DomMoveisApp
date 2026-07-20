// src/api/client.ts
import axios from 'axios';

const DEFAULT_API_URL = 'http://177.153.33.15:3000/api';

function normalizeApiUrl(rawUrl?: string): string {
  if (!rawUrl || rawUrl.trim().length === 0) {
    return DEFAULT_API_URL;
  }

  let url = rawUrl.trim();

  if (!/^https?:\/\//i.test(url)) {
    url = `http://${url}`;
  }

  // This backend is served over plain HTTP on port 3000.
  url = url.replace(/^https:\/\/177\.153\.33\.15:3000/i, 'http://177.153.33.15:3000');

  return url;
}

const apiBaseUrl = normalizeApiUrl(import.meta.env.VITE_API_URL);

export const apiClient = axios.create({
  baseURL: apiBaseUrl,
  headers: { 'Content-Type': 'application/json' },
  timeout: 20000,
});

// Adds Authorization header when token exists.
apiClient.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('@DomMoveis:token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const isNetworkError = !error?.response;
    if (isNetworkError) {
      const targetUrl = error?.config?.baseURL
        ? `${error.config.baseURL}${error.config.url || ''}`
        : error?.config?.url || 'URL desconhecida';
      error.message = `Network Error ao acessar ${targetUrl}`;
    }
    return Promise.reject(error);
  }
);