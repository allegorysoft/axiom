import { environmentStore } from '../environment/environment-store';
import type { HttpRequest } from './http-client';
import { getHttpClient } from './http-client-factory';

interface ApiRequest extends HttpRequest {
  moduleName?: string;
}

export class ApiClient {
  constructor(protected readonly http = getHttpClient()) {}

  get<T>(path: string, request?: ApiRequest) {
    const { moduleName, ...httpRequest } = request ?? {};
    return this.http.get<T>(this.resolve(path, moduleName), httpRequest);
  }

  post<T>(path: string, body?: unknown, request?: ApiRequest) {
    return this.http.post<T>(
      this.resolve(path, request?.moduleName),
      body,
      request,
    );
  }

  put<T>(path: string, body?: unknown, request?: ApiRequest) {
    return this.http.put<T>(
      this.resolve(path, request?.moduleName),
      body,
      request,
    );
  }

  patch<T>(path: string, body?: unknown, request?: ApiRequest) {
    return this.http.patch<T>(
      this.resolve(path, request?.moduleName),
      body,
      request,
    );
  }

  delete<T>(path: string, request?: ApiRequest) {
    return this.http.delete<T>(
      this.resolve(path, request?.moduleName),
      request,
    );
  }

  resolve(path: string, moduleName?: string): string {
    const key = moduleName || 'Default';
    const endpoints = environmentStore.get().environment?.endpoints;
    const endpoint = endpoints?.[key];
    const fallback = endpoints?.['Default'];

    if (!endpoint && !fallback) {
      throw new Error(`Module '${key}' is not configured in environment.`);
    }

    return `${endpoint?.url || fallback?.url}${path}`;
  }
}

let apiClient: ApiClient | undefined;
export function getApiClient() {
  return (apiClient ??= new ApiClient());
}
