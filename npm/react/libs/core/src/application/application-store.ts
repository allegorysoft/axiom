import { createStore } from '../store/axiom-store';
import type {
  ApplicationConfiguration,
  ApplicationSettings,
  ApplicationStore,
} from './application';

const initialState: ApplicationConfiguration = { settings: undefined };
const baseStore = createStore(initialState);

export const applicationStore: ApplicationStore = Object.assign(baseStore, {
  setApplication(application: ApplicationConfiguration | undefined): void {
    baseStore.set(() => ({ ...application }));
  },

  getSettings(): ApplicationSettings | undefined {
    const application = baseStore.get();
    return application?.settings;
  },
  patchSettings(settings: ApplicationSettings): void {
    baseStore.set((application) => {
      return {
        ...application,
        settings: { ...application.settings, ...settings },
      };
    });
  },

  reset(): void {
    baseStore.set(() => initialState);
  },
});
