import type { ProblemDetails } from './types'

/** Thrown for any non-2xx response; carries the parsed RFC7807 body when present. */
export class ApiError extends Error {
  readonly status: number
  readonly problem: ProblemDetails

  constructor(status: number, problem: ProblemDetails) {
    super(problem.title || `Request failed with status ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.problem = problem
  }
}

const JSON_HEADERS = { 'Content-Type': 'application/json' }

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let res: Response
  try {
    res = await fetch(`/api${path}`, init)
  } catch {
    throw new ApiError(0, {
      title: 'Network error',
      status: 0,
      detail: 'Could not reach the server. Is the API running?',
    })
  }

  if (res.status === 204) {
    return undefined as T
  }

  const text = await res.text()
  const body = text ? JSON.parse(text) : undefined

  if (!res.ok) {
    const problem: ProblemDetails = body ?? {
      title: res.statusText || 'Request failed',
      status: res.status,
    }
    throw new ApiError(res.status, problem)
  }

  return body as T
}

export const http = {
  get: <T>(path: string) => request<T>(path),

  post: <T>(path: string, body: unknown) =>
    request<T>(path, {
      method: 'POST',
      headers: JSON_HEADERS,
      body: JSON.stringify(body),
    }),

  put: <T>(path: string, body: unknown) =>
    request<T>(path, {
      method: 'PUT',
      headers: JSON_HEADERS,
      body: JSON.stringify(body),
    }),

  patch: <T>(path: string, body: unknown) =>
    request<T>(path, {
      method: 'PATCH',
      headers: JSON_HEADERS,
      body: JSON.stringify(body),
    }),
}
