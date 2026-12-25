import { getErrorHandler } from '@axiomframework/react-core';

import { configureProfile } from './profile/config';
import { configureApplicationSettings } from './app-settings/config';
import { initPreferencesSync } from './preferences/preferences-store';
import { handleConflictEror } from './error/http-conflict-status-error';

export function configureTheme() {
  getErrorHandler().set({
    handlers: {
      409: handleConflictEror,
    },
  });
  configureProfile();
  configureApplicationSettings();
  initPreferencesSync();
}
