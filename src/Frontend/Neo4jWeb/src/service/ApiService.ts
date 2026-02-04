import type { IApiService } from './IApiService'

export class ApiService implements IApiService {
  readonly #baseUrl = ''

  /// private method to handle all fetching
  async #fetch<TResponse>(endpoint: string, options: RequestInit = {}): Promise<TResponse> {
    const response = await fetch(`${this.#baseUrl}${endpoint}`, {
      ...options,
      headers: {
        'Content-Type': 'application/json',
      },
    })

    if (!response.ok) {
      throw new Error(`API Error: ${response.status}`)
    }

    return response.status === 204 ? ({} as TResponse) : response.json()
  }

  /// make sure endpoint starts with /
  get<T>(endpoint: string): Promise<T> {
    return this.#fetch<T>(endpoint, { method: 'GET' })
  }

  /// make sure endpoint starts with /
  post<TResponse, TBody extends object>(endpoint: string, body: TBody): Promise<TResponse> {
    return this.#fetch<TResponse>(endpoint, { method: 'POST', body: JSON.stringify(body) })
  }

  put<TResponse, TBody extends object>(endpoint: string, body: TBody): Promise<TResponse> {
    return this.#fetch<TResponse>(endpoint, { method: 'PUT', body: JSON.stringify(body) })
  }

  patch<TResponse, TBody extends object>(endpoint: string, body: TBody): Promise<TResponse> {
    return this.#fetch<TResponse>(endpoint, { method: 'PATCH', body: JSON.stringify(body) })
  }

  delete<TResponse>(endpoint: string): Promise<TResponse> {
    return this.#fetch<TResponse>(endpoint, { method: 'DELETE' })
  }
}
