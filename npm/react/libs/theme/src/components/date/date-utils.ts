export const DATE_FORMAT: Intl.DateTimeFormatOptions = {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  timeZone: 'UTC',
};

export function parseDateValue(value?: string): Date | undefined {
  if (!value) {
    return undefined;
  }

  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value);
  if (!match) {
    return undefined;
  }

  const date = new Date(
    Date.UTC(Number(match[1]), Number(match[2]) - 1, Number(match[3])),
  );
  if (
    date.getUTCFullYear() !== Number(match[1]) ||
    date.getUTCMonth() !== Number(match[2]) - 1 ||
    date.getUTCDate() !== Number(match[3])
  ) {
    return undefined;
  }

  return date;
}

export function formatDateValue(
  value: string | undefined,
  locale?: string,
): string {
  const date = parseDateValue(value);
  if (!date) {
    return '';
  }

  return new Intl.DateTimeFormat(locale, DATE_FORMAT).format(date);
}

export function getDatePlaceholder(locale?: string): string {
  const parts = new Intl.DateTimeFormat(locale, DATE_FORMAT).formatToParts(
    new Date(Date.UTC(2001, 10, 22)),
  );

  return parts
    .map((part) => {
      if (part.type === 'day') {
        return 'dd';
      }
      if (part.type === 'month') {
        return 'mm';
      }
      if (part.type === 'year') {
        return 'yyyy';
      }

      return part.value;
    })
    .join('');
}

export function parseDisplayDate(
  value: string,
  locale?: string,
): string | undefined {
  const numbers = value.match(/\d+/g);
  const sample = new Date(Date.UTC(2001, 10, 22));
  const fields = new Intl.DateTimeFormat(locale, DATE_FORMAT)
    .formatToParts(sample)
    .filter((part) => ['day', 'month', 'year'].includes(part.type))
    .map((part) => part.type);

  if (!numbers || numbers.length !== fields.length) {
    return undefined;
  }

  const dateParts: Record<string, number> = {};
  fields.forEach((field, index) => {
    dateParts[field] = Number(numbers[index]);
  });

  const year = dateParts.year < 100 ? dateParts.year + 2000 : dateParts.year;
  const date = new Date(Date.UTC(year, dateParts.month - 1, dateParts.day));
  if (
    date.getUTCFullYear() !== year ||
    date.getUTCMonth() !== dateParts.month - 1 ||
    date.getUTCDate() !== dateParts.day
  ) {
    return undefined;
  }

  return normalizeToUtc(date);
}

export function toCalendarDate(value: string): Date | undefined {
  const date = parseDateValue(value);
  if (!date) {
    return undefined;
  }

  return new Date(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate());
}

export function normalizeToUtc(date: Date): string {
  const year = date.getUTCFullYear().toString().padStart(4, '0');
  const month = (date.getUTCMonth() + 1).toString().padStart(2, '0');
  const day = date.getUTCDate().toString().padStart(2, '0');

  return `${year}-${month}-${day}`;
}
