import type { InjectionKey } from 'vue'

// define Ai service interface
export interface IApiService {
  get: <TResponse>(endpoint: string) => Promise<TResponse>
  post: <TResponse, TBody extends object>(endpoint: string, body: TBody) => Promise<TResponse>
  put: <TResponse, TBody extends object>(endpoint: string, body: TBody) => Promise<TResponse>
  patch: <TResponse, TBody extends object>(endpoint: string, body: TBody) => Promise<TResponse>
  delete: <TResponse>(endpoint: string) => Promise<TResponse>
}

export const IApiService: InjectionKey<IApiService> = Symbol('IApiService')
