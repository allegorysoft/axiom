import { createApiClient } from '@axiomframework/react-core/proxy';
import { createKiotaAdapter } from '../http/kiota-adapter';
import { applicationStore } from '../application/application-store';
import { provideInitializers } from '../initializer/registry';

export function initializeSetting() {
  provideInitializers({
    configure: () => {
      const client = createApiClient(createKiotaAdapter('Setting'));
      client.api.axiom.application.settings
        .get()
        .then((settings) => {
          applicationStore.patchSettings(settings?.additionalData ?? {});
        })
        .catch((error: unknown) => {
          console.error('Failed to initialize application settings.', error);
        });
    },
  });
}
