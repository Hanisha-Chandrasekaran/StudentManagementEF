/**
 * Turns an Axios error into a friendly message.
 * Handles plain-text API errors, ASP.NET validation payloads and network errors.
 */
export function getErrorMessage(error, fallback = 'Something went wrong. Please try again.') {
  const response = error && error.response;

  if (!response) {
    return fallback;
  }

  if (response.status === 403) {
    return 'You do not have permission to perform this action.';
  }

  const data = response.data;

  if (typeof data === 'string' && data.trim()) {
    return data;
  }

  if (data && typeof data === 'object') {
    if (data.errors && typeof data.errors === 'object') {
      const first = Object.values(data.errors).flat()[0];
      if (first) return String(first);
    }

    if (typeof data.message === 'string' && data.message) {
      return data.message;
    }

    const firstArrayMessage = Object.values(data)
      .filter(Array.isArray)
      .flat()
      .find((v) => typeof v === 'string');

    if (firstArrayMessage) return firstArrayMessage;
  }

  return fallback;
}
