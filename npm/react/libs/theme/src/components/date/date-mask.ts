import { useMaskito } from '@maskito/react';
import { useMemo } from 'react';

import { getDateFormat, getTimeFormat } from './date-utils';

export function useDateMask(locale?: string, showTime = false) {
  const options = useMemo(
    () => ({
      mask: buildMask(
        new Intl.DateTimeFormat(locale, getDateFormat(showTime)).formatToParts(
          new Date(Date.UTC(2001, 10, 22, 17, 8, 9)),
        ),
        locale,
      ),
    }),
    [locale, showTime],
  );
  return useMaskito({ options });
}

export function useTimeMask(locale?: string) {
  const options = useMemo(
    () => ({
      mask: buildMask(
        new Intl.DateTimeFormat(locale, getTimeFormat()).formatToParts(
          new Date(Date.UTC(2001, 10, 22, 17, 8, 9)),
        ),
        locale,
      ),
    }),
    [locale],
  );
  return useMaskito({ options });
}

function buildMask(
  parts: Intl.DateTimeFormatPart[],
  locale?: string,
): (string | RegExp)[] {
  const mask: (string | RegExp)[] = [];
  const digits = Array.from({ length: 10 }, (_, digit) =>
    new Intl.NumberFormat(locale, { useGrouping: false }).format(digit),
  );
  const digitPattern = new RegExp(`[0-9${digits.join('')}]`);

  for (const part of parts) {
    if (
      ['day', 'month', 'year', 'hour', 'minute', 'second'].includes(part.type)
    ) {
      const size = part.type === 'year' ? 4 : 2;
      for (let index = 0; index < size; index += 1) mask.push(digitPattern);
    } else if (part.type === 'dayPeriod') {
      for (let index = 0; index < Array.from(part.value).length; index += 1) {
        mask.push(/[\p{L}\s.]/u);
      }
    } else {
      mask.push(...Array.from(part.value));
    }
  }

  return mask;
}

export function getBrowserLocale(): string | undefined {
  return typeof navigator === 'undefined' ? undefined : navigator.language;
}
