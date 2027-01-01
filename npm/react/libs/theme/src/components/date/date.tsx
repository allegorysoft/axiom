import { type ChangeEvent, type FocusEvent, useEffect, useState } from 'react';

import { HugeiconsIcon } from '@hugeicons/react';
import { Calendar03Icon } from '@hugeicons/core-free-icons';
import { useLocalizer } from '@axiomframework/react-core';

import { Calendar } from '../ui/calendar';
import {
  InputGroup,
  InputGroupAddon,
  InputGroupButton,
  InputGroupInput,
} from '../ui/input-group';
import { Popover, PopoverContent, PopoverTrigger } from '../ui/popover';

import type { DateInputProps } from './models';
import {
  formatDateValue,
  normalizeToUtc,
  parseDisplayDate,
  toCalendarDate,
} from './date-utils';
import { getBrowserLocale, useDateMask } from './date-mask';

export function AxiomDateInput({
  value,
  onChange,
  onBlur,
  placeholder,
  disabled,
  className,
  ...props
}: DateInputProps) {
  const culture = useLocalizer((state) => state.culture.name);
  const locale = culture || getBrowserLocale();

  const dateMask = useDateMask(locale);
  const [open, setOpen] = useState(false);
  const [text, setText] = useState(() => formatDateValue(value, locale));
  const selectedDate = value ? toCalendarDate(value) : undefined;

  useEffect(() => setText(formatDateValue(value, locale)), [value, locale]);

  const inputProps = {
    ...props,
    type: 'text' as const,
    value: text,
    placeholder,
    autoComplete: 'off',
    disabled,

    ref: dateMask,
    onChange: (event: ChangeEvent<HTMLInputElement>) =>
      setText(event.currentTarget.value),
    onBlur: (event: FocusEvent<HTMLInputElement>) => {
      onBlur?.(event);
      const parsed = parseDisplayDate(event.currentTarget.value, locale);
      if (parsed) {
        onChange?.(parsed);
        setText(formatDateValue(parsed, locale));
      }
    },
  };

  return (
    <Popover
      open={open}
      onOpenChange={(open) => {
        setOpen(open);
      }}
    >
      <InputGroup className={className}>
        <InputGroupInput {...inputProps} />
        <InputGroupAddon align="inline-end">
          <PopoverTrigger
            render={
              <InputGroupButton
                type="button"
                disabled={disabled}
                aria-label="Pick a date"
              >
                <HugeiconsIcon icon={Calendar03Icon} strokeWidth={2} />
              </InputGroupButton>
            }
          />
        </InputGroupAddon>
      </InputGroup>
      <PopoverContent className="w-auto p-0" align="start">
        <Calendar
          mode="single"
          selected={selectedDate}
          onSelect={(date) => {
            if (!date) {
              return;
            }
            const nextValue = normalizeToUtc(
              new Date(
                Date.UTC(date.getFullYear(), date.getMonth(), date.getDate()),
              ),
            );
            onChange?.(nextValue);
            setText(formatDateValue(nextValue, locale));
            setOpen(false);
          }}
        />
      </PopoverContent>
    </Popover>
  );
}
