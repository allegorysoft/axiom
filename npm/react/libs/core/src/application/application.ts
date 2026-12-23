import type { AxiomStore } from '../models/common';

export interface ApplicationConfiguration {
  settings?: ApplicationSettings;
  features?: ApplicationFeatures;
}

export type ApplicationSettings = Record<string, unknown>;
export type ApplicationFeatures = Record<string, unknown>;

export interface ApplicationStore extends AxiomStore<ApplicationConfiguration> {
  setApplication(application: ApplicationConfiguration | undefined): void;

  getSettings(): ApplicationSettings | undefined;
  patchSettings(settings: ApplicationSettings): void;

  getFeatures(): ApplicationFeatures | undefined;
  patchFeatures(features: ApplicationFeatures): void;

  reset(): void;
}
