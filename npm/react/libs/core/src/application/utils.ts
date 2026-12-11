const ISO_DATETIME = /^(\d{4})-(\d{2})-(\d{2})T/;
const isValidDate = (d: Date) => !Number.isNaN(d.getTime());

function isValidIsoDateTime(value: string, [, y, m, d]: RegExpExecArray) {
  const day = new Date(Date.UTC(+y, +m - 1, +d));
  return (
    day.getUTCMonth() === +m - 1 &&
    day.getUTCDate() === +d &&
    isValidDate(new Date(value))
  );
}

export function getSettingValue<T>(value: unknown): T | null | undefined {
  if (value == null || Array.isArray(value)) {
    return value as T | null | undefined;
  }

  if (value instanceof Date) {
    return isValidDate(value) ? (value as T) : undefined;
  }

  if (typeof value === 'object') {
    const proto = Object.getPrototypeOf(value);
    return proto === Object.prototype || proto === null
      ? (value as T)
      : undefined;
  }

  if (typeof value === 'string') {
    const match = ISO_DATETIME.exec(value);
    if (match && !isValidIsoDateTime(value, match)) {
      return undefined;
    }
  }

  return value as T;
}
