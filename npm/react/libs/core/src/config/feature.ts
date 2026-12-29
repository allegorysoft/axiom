import { createApiClient } from '@axiomframework/react-core/proxy';
import { provideInitializers } from '../initializer/registry';
import { createKiotaAdapter } from '../http/kiota-adapter';
import { applicationStore } from '../application/application-store';

export function initializeFeature() {
  provideInitializers({
    configure: () => {
      const client = createApiClient(createKiotaAdapter('Feature'));
      client.api.axiom.application.features
        .get()
        .then((features) => {
          applicationStore.patchSettings(features?.additionalData ?? {});
        })
        .catch((error: unknown) => {
          console.error('Failed to initialize application features.', error);
        });
    },
  });
}
