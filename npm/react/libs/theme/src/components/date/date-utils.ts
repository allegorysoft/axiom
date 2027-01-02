export const DATE_FORMAT: Intl.DateTimeFormatOptions = {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  timeZone: 'UTC',
};

const SAMPLE_DATE = new Date(Date.UTC(2001, 10, 22, 17, 8, 9));
const TIME_FIELDS: readonly string[] = ['hour', 'minute', 'second'];

export function getDateFormat(showTime = false): Intl.DateTimeFormatOptions {
  return showTime ? { ...DATE_FORMAT, ...getTimeFormat() } : DATE_FORMAT;
}

export function getTimeFormat(): Intl.DateTimeFormatOptions {
  return {
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
    timeZone: 'UTC',
  };
}

export function parseDateValue(value?: string): Date | undefined {
  const match =
    value &&
    /^(\d{4})-(\d{2})-(\d{2})(?:T(\d{2}):(\d{2}):(\d{2})Z)?$/.exec(value);
  if (!match) return undefined;

  const [year, month, day, hour, minute, second] = match
    .slice(1)
    .map((part) => Number(part ?? 0));
  return utcDate(year, month, day, hour, minute, second);
}

export function formatDateValue(
  value: string | undefined,
  locale?: string,
  showTime = false,
): string {
  const date = parseDateValue(value);
  return date
    ? new Intl.DateTimeFormat(locale, getDateFormat(showTime)).format(date)
    : '';
}

export function formatTimeValue(
  value: string | undefined,
  locale?: string,
): string {
  const date = parseDateValue(value);
  return date
    ? new Intl.DateTimeFormat(locale, getTimeFormat()).format(date)
    : '';
}

export function parseTimeValue(
  value: string,
  locale?: string,
): [number, number, number] | undefined {
  const values = parseLocalizedParts(
    value,
    locale,
    getTimeFormat(),
    TIME_FIELDS,
  );
  if (!values) return undefined;

  const { hour, minute, second } = values;
  if (hour > 23 || minute > 59 || second > 59) return undefined;
  return [hour, minute, second];
}

export function parseDisplayDate(
  value: string,
  locale?: string,
  showTime = false,
): string | undefined {
  const values = parseLocalizedParts(value, locale, getDateFormat(showTime), [
    'day',
    'month',
    'year',
    ...TIME_FIELDS,
  ]);
  if (!values) return undefined;

  const year = values.year < 100 ? values.year + 2000 : values.year;
  const date = utcDate(
    year,
    values.month,
    values.day,
    values.hour ?? 0,
    values.minute ?? 0,
    values.second ?? 0,
  );
  return date ? normalizeToUtc(date, showTime) : undefined;
}

export function toCalendarDate(value: string): Date | undefined {
  const date = parseDateValue(value);
  return date
    ? new Date(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate())
    : undefined;
}

export function normalizeToUtc(date: Date, showTime = false): string {
  const pad = (value: number, size = 2) => value.toString().padStart(size, '0');
  const dateValue = `${pad(date.getUTCFullYear(), 4)}-${pad(date.getUTCMonth() + 1)}-${pad(date.getUTCDate())}`;

  return showTime
    ? `${dateValue}T${pad(date.getUTCHours())}:${pad(date.getUTCMinutes())}:${pad(date.getUTCSeconds())}Z`
    : dateValue;
}

function utcDate(
  year: number,
  month: number,
  day: number,
  hour = 0,
  minute = 0,
  second = 0,
): Date | undefined {
  const date = new Date(Date.UTC(year, month - 1, day, hour, minute, second));
  const valid =
    date.getUTCFullYear() === year &&
    date.getUTCMonth() === month - 1 &&
    date.getUTCDate() === day &&
    hour <= 23 &&
    minute <= 59 &&
    second <= 59;
  return valid ? date : undefined;
}

function parseLocalizedParts(
  value: string,
  locale: string | undefined,
  options: Intl.DateTimeFormatOptions,
  types: readonly string[],
): Record<string, number> | undefined {
  const parts = new Intl.DateTimeFormat(locale, options).formatToParts(
    SAMPLE_DATE,
  );
  const fields = parts
    .filter((part) => types.includes(part.type))
    .map((part) => part.type);

  const formatter = new Intl.NumberFormat(locale, { useGrouping: false });
  let normalized = value;
  for (let digit = 0; digit < 10; digit += 1) {
    normalized = normalized.replaceAll(formatter.format(digit), String(digit));
  }
  const numbers = normalized.match(/\d+/g);
  if (!numbers || numbers.length !== fields.length) return undefined;
  if (
    numbers.some(
      (number, index) =>
        TIME_FIELDS.includes(fields[index]) && number.length !== 2,
    )
  )
    return undefined;

  const values: Record<string, number> = {};
  fields.forEach((field, index) => {
    values[field] = Number(numbers[index]);
  });

  if (parts.some((part) => part.type === 'dayPeriod')) {
    const input = value.toLocaleLowerCase();
    const period = (hour: number) =>
      new Intl.DateTimeFormat(locale, getTimeFormat())
        .formatToParts(new Date(Date.UTC(2001, 10, 22, hour)))
        .find((part) => part.type === 'dayPeriod')
        ?.value?.toLocaleLowerCase();
    const am = period(8);
    const pm = period(20);
    if (pm && input.includes(pm)) {
      values.hour = values.hour === 12 ? 12 : values.hour + 12;
    } else if (am && input.includes(am)) {
      values.hour = values.hour === 12 ? 0 : values.hour;
    } else {
      return undefined;
    }
  }
  return values;
}
