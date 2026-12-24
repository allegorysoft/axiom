import {
  isDevMode,
  environmentStore,
  configureCore,
} from '@axiomframework/react-core';
import { configureShared } from '@axiomframework/react-shared';
import { configureOAuth } from '@axiomframework/react-oauth';
import {
  configureTheme,
  provideNavItems,
} from '@axiomframework/react-theme/components';
import { configureAccount } from '@axiomframework/react-account/config';
import { configureFeature } from '@axiomframework/react-feature-management/config';

export async function loadEnvironment() {
  const environment = isDevMode()
    ? (await import('../environments/environment')).environment
    : (await import('../environments/environment.production')).environment;

  environmentStore.setEnvironment(environment);
}

export function configureApplication() {
  configureCore({ localization: { remote: { skipProvider: true } } });
  configureShared();
  configureFeature();
  configureOAuth({ skipDiscovery: true });
  configureTheme();
  configureAccount();
  provideNavItems();
}
