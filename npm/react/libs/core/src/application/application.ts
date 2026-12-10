import type { AxiomStore } from '../models/common';

export interface ApplicationConfiguration {
  settings?: ApplicationSettings;
}

export type ApplicationSettings = Record<string, unknown>;

export interface ApplicationStore extends AxiomStore<ApplicationConfiguration> {
  setApplication(application: ApplicationConfiguration | undefined): void;

  getSettings(): ApplicationSettings | undefined;
  patchSettings(settings: ApplicationSettings): void;

  reset(): void;
}
