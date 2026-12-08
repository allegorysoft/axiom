import { AnonymousAuthenticationProvider } from '@microsoft/kiota-abstractions';
import {
  FetchRequestAdapter,
  HttpClient,
} from '@microsoft/kiota-http-fetchlibrary';
import { getApiClient } from './api-client';
import { getHttpClient } from './http-client-factory';

export function createKiotaAdapter(moduleName?: string) {
  const http = getHttpClient();

  const adapter = new FetchRequestAdapter(
    new AnonymousAuthenticationProvider(),
    undefined,
    undefined,
    new HttpClient((url, request) =>
      http.send(url, { ...request, signal: request.signal ?? undefined }),
    ),
  );
  adapter.baseUrl = getApiClient().resolve('', moduleName).replace(/\/+$/, '');

  return adapter;
}
