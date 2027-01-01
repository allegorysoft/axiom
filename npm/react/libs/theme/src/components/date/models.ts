import type { ComponentProps } from 'react';

export type DateSegment =
  | {
      kind:
        'day' | 'month' | 'year' | 'hour' | 'minute' | 'second' | 'dayPeriod';
      length: number;
    }
  | { kind: 'literal'; value: string };

export type DateParts = { day: number; month: number; year: number };

export type DateInputProps = Omit<
  ComponentProps<'input'>,
  'type' | 'value' | 'defaultValue' | 'onChange'
> & {
  value?: string;
  onChange?: (value: string) => void;
  showTime?: boolean;
};
