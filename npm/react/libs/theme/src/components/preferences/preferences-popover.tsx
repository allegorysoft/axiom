import { HugeiconsIcon } from '@hugeicons/react';
import { PaletteIcon as Palette } from '@hugeicons/core-free-icons';

import {
  type Theme,
  useTheme,
  useTranslation,
} from '@axiomframework/react-core';

import { Button } from '../ui/button';
import {
  Select,
  SelectContent,
  SelectGroup,
  SelectItem,
  SelectLabel,
  SelectTrigger,
  SelectValue,
} from '../ui/select';
import { Label } from '../ui/label';
import {
  Popover,
  PopoverContent,
  PopoverDescription,
  PopoverHeader,
  PopoverTitle,
  PopoverTrigger,
} from '../ui/popover';

import {
  type ColorThemeVariants,
  type FontVariants,
  type SidebarVariants,
  type BaseSize,
  type RadiusValue,
  COLOR_THEME_OPTIONS,
  FONT_OPTIONS,
  SEGMENTED_OPTIONS,
  getOption,
} from './options';
import type { Preferences } from './preferences';
import { PreferenceOption } from './preference-option';
import { preferencesStore } from './preferences-store';
import { usePreferences } from './preferences-hooks';

export function PreferencesPopover() {
  const t = useTranslation();
  const { theme, setTheme } = useTheme();
  const preferences = usePreferences();

  return (
    <Popover>
      <PopoverTrigger
        render={
          <Button
            variant="outline"
            size="icon"
            className="cursor-pointer"
            aria-label="Preferences"
          >
            <HugeiconsIcon icon={Palette} strokeWidth={2} />
          </Button>
        }
      />

      <PopoverContent
        align="end"
        data-preferences-panel
        className="max-h-(--available-height) w-[min(18rem,calc(100vw-2rem))] p-3"
      >
        <PopoverHeader>
          <PopoverTitle>{t('AxiomTheme:Preferences')}</PopoverTitle>
          <PopoverDescription>
            {t('AxiomTheme:PreferencesDescription')}
          </PopoverDescription>
        </PopoverHeader>

        <div className="flex min-h-0 flex-1 flex-col gap-3 overflow-y-auto overscroll-contain">
          <ColorTheme preferences={preferences} />

          <Font preferences={preferences} />

          <PreferenceOption
            label={t('AxiomTheme:Theme')}
            options={SEGMENTED_OPTIONS.theme}
            value={theme}
            onChange={(value) => setTheme(value as Theme)}
          />

          <PreferenceOption
            label={t('AxiomTheme:NavbarBehavior')}
            options={SEGMENTED_OPTIONS.navbar}
            value={preferences.navbarBehavior}
            onChange={(value) =>
              preferencesStore.patchPreferences({ navbarBehavior: value })
            }
          />

          <PreferenceOption
            label={t('AxiomTheme:SidebarStyle')}
            options={SEGMENTED_OPTIONS.sidebar}
            value={preferences.sidebarStyle}
            onChange={(value) =>
              preferencesStore.patchPreferences({
                sidebarStyle: value as SidebarVariants,
              })
            }
          />

          <PreferenceOption
            label={t('AxiomTheme:TabBar')}
            options={SEGMENTED_OPTIONS.tabBar}
            value={preferences.tabBar}
            onChange={(value) =>
              preferencesStore.patchPreferences({ tabBar: value })
            }
          />

          <PreferenceOption
            label={t('AxiomTheme:ContainerWidth')}
            options={SEGMENTED_OPTIONS.container}
            value={preferences.container}
            onChange={(value) =>
              preferencesStore.patchPreferences({ container: value })
            }
          />

          <PreferenceOption
            label={t('AxiomTheme:Scale')}
            options={SEGMENTED_OPTIONS.scale}
            value={preferences.scale}
            onChange={(value) =>
              preferencesStore.patchPreferences({
                scale: value as BaseSize,
              })
            }
          />

          <PreferenceOption
            label={t('AxiomTheme:Radius')}
            options={SEGMENTED_OPTIONS.radius}
            value={preferences.radius}
            onChange={(value) =>
              preferencesStore.patchPreferences({
                radius: value as RadiusValue,
              })
            }
          />

          <Button
            variant="outline"
            className="w-full"
            onClick={() => preferencesStore.resetPreferences()}
          >
            {t('AxiomTheme:RestoreDefaults')}
          </Button>
        </div>
      </PopoverContent>
    </Popover>
  );
}

function ColorTheme({ preferences }: { preferences: Preferences }) {
  const t = useTranslation();
  const colorTheme = getOption(COLOR_THEME_OPTIONS, preferences.colorTheme);

  return (
    <div className="flex flex-col gap-2">
      <Label>{t('AxiomTheme:ColorTheme')}</Label>
      <Select
        value={preferences.colorTheme}
        onValueChange={(value) => {
          if (value) {
            preferencesStore.patchPreferences({
              colorTheme: value as ColorThemeVariants,
            });
          }
        }}
      >
        <SelectTrigger className="w-full">
          <SelectValue
            render={() => (
              <div className="flex items-center gap-2">
                <span
                  className="w-2 h-2 rounded-full"
                  style={{ backgroundColor: colorTheme?.color }}
                />
                {colorTheme?.label}
              </div>
            )}
          />
        </SelectTrigger>

        <SelectContent>
          {COLOR_THEME_OPTIONS.map((option) => (
            <SelectItem key={option.value} value={option.value}>
              <div className="flex items-center gap-2">
                <span
                  className="w-2 h-2 rounded-full"
                  style={{ backgroundColor: option.color }}
                />
                {option.label}
              </div>
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
    </div>
  );
}

function Font({ preferences }: { preferences: Preferences }) {
  const t = useTranslation();
  const font = getOption(FONT_OPTIONS, preferences.font);

  return (
    <div className="flex flex-col gap-1">
      <Label>{t('AxiomTheme:Font')}</Label>
      <Select
        value={preferences.font}
        onValueChange={(value) => {
          if (value) {
            preferencesStore.patchPreferences({
              font: value as FontVariants,
            });
          }
        }}
      >
        <SelectTrigger className="w-full">
          <SelectValue render={() => <span>{font?.label}</span>} />
        </SelectTrigger>

        <SelectContent>
          {Array.from(new Set(FONT_OPTIONS.map((option) => option.group))).map(
            (group) => (
              <SelectGroup key={group}>
                <SelectLabel>{group}</SelectLabel>
                {FONT_OPTIONS.filter((option) => option.group === group).map(
                  (option) => (
                    <SelectItem key={option.value} value={option.value}>
                      {option.label}
                    </SelectItem>
                  ),
                )}
              </SelectGroup>
            ),
          )}
        </SelectContent>
      </Select>
    </div>
  );
}
