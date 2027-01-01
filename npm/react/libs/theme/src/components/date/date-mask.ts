import type { MaskitoOptions } from '@maskito/core';
import { useMaskito } from '@maskito/react';

import { DATE_FORMAT } from './date-utils';

export function useDateMask(locale?: string) {
  const sample = new Date(Date.UTC(2001, 10, 22));
  const parts = new Intl.DateTimeFormat(locale, DATE_FORMAT).formatToParts(
    sample,
  );
  const mask: (string | RegExp)[] = [];

  for (const part of parts) {
    if (part.type === 'day' || part.type === 'month' || part.type === 'year') {
      const size = part.type === 'year' ? 4 : 2;
      for (let index = 0; index < size; index += 1) mask.push(/\d/);
    } else {
      mask.push(part.value);
    }
  }

  const maskOptions: MaskitoOptions = { mask };
  return useMaskito({ options: maskOptions });
}

export function getBrowserLocale(): string | undefined {
  return typeof navigator === 'undefined' ? undefined : navigator.language;
}
