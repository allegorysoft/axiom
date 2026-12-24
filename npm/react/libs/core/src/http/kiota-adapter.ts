import {
  type RequestOption,
  AnonymousAuthenticationProvider,
} from '@microsoft/kiota-abstractions';
import {
  FetchRequestAdapter,
  HttpClient,
} from '@microsoft/kiota-http-fetchlibrary';
import { getApiClient } from './api-client';
import { getHttpClient } from './http-client-factory';

const adapters = new Map<string, FetchRequestAdapter>();

const abortSignalRequestOptionKey = 'AbortSignalRequestOptionKey';
export class AbortSignalRequestOption implements RequestOption {
  private readonly abortSignal: AbortSignal;

  constructor(abortSignal: AbortSignal) {
    this.abortSignal = abortSignal;
  }

  getKey(): string {
    return abortSignalRequestOptionKey;
  }

  getAbortSignal(): AbortSignal {
    return this.abortSignal;
  }
}

class AbortSignalHttpClient extends HttpClient {
  override executeFetch(
    url: string,
    requestInit: RequestInit,
    requestOptions?: Record<string, RequestOption>,
  ): Promise<Response> {
    const option = requestOptions?.[abortSignalRequestOptionKey] as
      AbortSignalRequestOption | undefined;
    const signal = option?.getAbortSignal();

    return super.executeFetch(
      url,
      signal ? { ...requestInit, signal } : requestInit,
      requestOptions,
    );
  }
}

export function createKiotaAdapter(moduleName?: string) {
  const baseUrl = getApiClient().resolve('', moduleName).replace(/\/+$/, '');
  const existing = adapters.get(baseUrl);
  if (existing) {
    return existing;
  }

  const http = getHttpClient();
  const adapter = new FetchRequestAdapter(
    new AnonymousAuthenticationProvider(),
    undefined,
    undefined,
    new AbortSignalHttpClient((url, request) =>
      http.send(url, { ...request, signal: request.signal ?? undefined }),
    ),
  );
  adapter.baseUrl = baseUrl;
  adapters.set(baseUrl, adapter);

  return adapter;
}
