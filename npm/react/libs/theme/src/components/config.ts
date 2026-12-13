import { configureProfile } from './profile/config';
import { configureApplicationSettings } from './app-settings/config';
import { initPreferencesSync } from './preferences/preferences-store';

export function configureTheme() {
  configureProfile();
  configureApplicationSettings();
  initPreferencesSync();
}
