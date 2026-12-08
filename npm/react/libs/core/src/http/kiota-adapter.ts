import { AnonymousAuthenticationProvider } from '@microsoft/kiota-abstractions';
import {
  FetchRequestAdapter,
  HttpClient,
} from '@microsoft/kiota-http-fetchlibrary';
import { getApiClient } from './api-client';
import { getHttpClient } from './http-client-factory';

const adapters = new Map<string, FetchRequestAdapter>();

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
    new HttpClient((url, request) =>
      http.send(url, { ...request, signal: request.signal ?? undefined }),
    ),
  );
  adapter.baseUrl = baseUrl;
  adapters.set(baseUrl, adapter);

  return adapter;
}
