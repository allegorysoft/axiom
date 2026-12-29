import {
  type ErrorHandlerOptions,
  provideErrorHandler,
} from '../error-handling/error-handler';
import type { HttpClientOptions } from '../http/http-client-factory';
import { provideHttpClient } from '../http/provider';
import {
  type LocalizationOptions,
  initializeLocalization,
} from './localization';
import { initializeFeature } from './feature';
import { initializeSetting } from './setting';

type CoreOptions = {
  errorHandler?: ErrorHandlerOptions;
  httpClient?: HttpClientOptions;
  localization?: LocalizationOptions;
};

export function configureCore(options?: CoreOptions) {
  provideErrorHandler(options?.errorHandler);
  provideHttpClient(options?.httpClient);

  initializeLocalization(options?.localization);
  initializeSetting();
  initializeFeature();
}
