type ErrorData = {
  message?: string;
  details?: unknown;
  error?: string;
};

type HttpLikeError = {
  message?: string;
  code?: string;
  config?: {
    baseURL?: string;
    url?: string;
    method?: string;
    timeout?: number;
    data?: unknown;
  };
  response?: {
    status?: number;
    statusText?: string;
    data?: unknown;
  };
};

export type RequestDebugInfo = {
  message: string;
  code?: string;
  method?: string;
  url?: string;
  online?: string;
  userAgent?: string;
  timeoutMs?: number;
  status?: number;
  statusText?: string;
  requestBody?: string;
  responseBody?: string;
};

function formatData(data: unknown): string | undefined {
  if (typeof data === 'undefined' || data === null) {
    return undefined;
  }

  if (typeof data === 'string') {
    return data;
  }

  try {
    return JSON.stringify(data);
  } catch {
    return String(data);
  }
}

function detailsToMessage(details: unknown): string | null {
  if (Array.isArray(details)) {
    const values = details
      .map((item) => (typeof item === 'string' ? item : JSON.stringify(item)))
      .filter(Boolean);
    return values.length > 0 ? values.join(' | ') : null;
  }

  if (details && typeof details === 'object') {
    return JSON.stringify(details);
  }

  if (typeof details === 'string') {
    return details;
  }

  return null;
}

export function extractApiErrorMessage(error: unknown, fallback = 'Erro inesperado'): string {
  const err = error as HttpLikeError;

  if (typeof err?.response?.data === 'string') {
    return err.response.data;
  }

  if (err?.response?.data && typeof err.response.data === 'object') {
    const data = err.response.data as ErrorData;

    if (typeof data.message === 'string' && data.message.trim().length > 0) {
      const details = detailsToMessage(data.details);
      return details ? `${data.message}: ${details}` : data.message;
    }

    if (typeof data.error === 'string' && data.error.trim().length > 0) {
      return data.error;
    }

    const details = detailsToMessage(data.details);
    if (details) {
      return details;
    }
  }

  if (typeof err?.message === 'string' && err.message.trim().length > 0) {
    return err.message;
  }

  return fallback;
}

export function extractRequestDebugInfo(error: unknown): RequestDebugInfo | null {
  const err = error as HttpLikeError;
  const hasConfig = Boolean(err?.config);
  const hasResponse = Boolean(err?.response);

  if (!hasConfig && !hasResponse) {
    return null;
  }

  const baseURL = err.config?.baseURL || '';
  const path = err.config?.url || '';
  const finalUrl = `${baseURL}${path}` || undefined;

  return {
    message: extractApiErrorMessage(error),
    code: err.code,
    method: err.config?.method?.toUpperCase(),
    url: finalUrl,
    online: typeof navigator !== 'undefined' ? (navigator.onLine ? 'true' : 'false') : 'unknown',
    userAgent: typeof navigator !== 'undefined' ? navigator.userAgent : undefined,
    timeoutMs: err.config?.timeout,
    status: err.response?.status,
    statusText: err.response?.statusText,
    requestBody: formatData(err.config?.data),
    responseBody: formatData(err.response?.data),
  };
}