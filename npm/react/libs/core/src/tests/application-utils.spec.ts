import { describe, expect, it } from 'vitest';

import { getSettingValue } from '../application/utils';

class Custom {}

describe('getSettingValue', () => {
  describe('passes through', () => {
    it.each([
      ['null', null],
      ['undefined', undefined],
      ['string', 'text'],
      ['number', 0],
      ['boolean', false],
      ['date-only string', '2024-02-30'], // no "T", so not validated
      ['ISO datetime', '2024-02-29T10:00:00Z'],
      ['ISO datetime with offset', '2024-02-28T23:30:00+05:00'],
      ['min .NET datetime', '0001-01-01T00:00:00'],
      ['plain object', { Host: '127.0.0.1', Port: 1234 }],
      ['null-prototype object', Object.create(null)],
      ['array', [1, 2]],
      ['valid Date', new Date()],
    ])('%s', (_, value) => {
      expect(getSettingValue(value)).toBe(value);
    });
  });

  describe('returns undefined for', () => {
    it.each([
      ['day rollover', '2024-02-30T00:00:00Z'],
      ['Feb 29 in a non-leap year', '2023-02-29T00:00:00Z'],
      ['month 13', '2024-13-01T00:00:00Z'],
      ['hour 25', '2024-02-28T25:00:00Z'],
      ['invalid Date', new Date(NaN)],
      ['class instance', new Custom()],
      ['Map', new Map()],
    ])('%s', (_, value) => {
      expect(getSettingValue(value)).toBeUndefined();
    });
  });
});
