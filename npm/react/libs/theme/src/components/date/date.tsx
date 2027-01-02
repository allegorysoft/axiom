import {
  type ChangeEvent,
  type FocusEvent,
  useCallback,
  useEffect,
  useState,
} from 'react';

import { HugeiconsIcon } from '@hugeicons/react';
import { Calendar03Icon } from '@hugeicons/core-free-icons';
import { useLocalizer, useTranslation } from '@axiomframework/react-core';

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
  formatTimeValue,
  normalizeToUtc,
  parseDateValue,
  parseDisplayDate,
  parseTimeValue,
  toCalendarDate,
} from './date-utils';
import { getBrowserLocale, useDateMask, useTimeMask } from './date-mask';

export function AxiomDateInput({
  ref,
  value,
  onChange,
  onBlur,
  disabled,
  showTime = false,
  className,
  ...props
}: DateInputProps) {
  const t = useTranslation();

  const culture = useLocalizer((state) => state.culture.name);
  const locale = culture || getBrowserLocale();

  const dateMask = useDateMask(locale, showTime);
  const timeMask = useTimeMask(locale);

  const [open, setOpen] = useState(false);

  const [text, setText] = useState(() =>
    formatDateValue(value, locale, showTime),
  );
  const [timeText, setTimeText] = useState(() =>
    formatTimeValue(value, locale),
  );

  const [selectedValue, setSelectedValue] = useState(value);
  const [month, setMonth] = useState(
    () => toCalendarDate(value ?? '') ?? new Date(),
  );

  const selected = selectedValue ? toCalendarDate(selectedValue) : undefined;
  const updateDate = useCallback(
    (nextValue?: string) => {
      const nextDate = nextValue ? toCalendarDate(nextValue) : undefined;
      setText(formatDateValue(nextValue, locale, showTime));
      setTimeText(formatTimeValue(nextValue, locale));
      setSelectedValue(nextDate ? nextValue : undefined);

      if (nextDate) {
        setMonth(nextDate);
      }
    },
    [locale, showTime],
  );

  const inputRef = useCallback(
    (node: HTMLInputElement | null) => {
      dateMask(node);

      if (typeof ref === 'function') {
        ref(node);
      } else if (ref) {
        ref.current = node;
      }
    },
    [dateMask, ref],
  );

  const commitValue = (nextValue: string) => {
    updateDate(nextValue);
    onChange?.(nextValue);
  };

  const commitTime = (nextTimeText: string): boolean => {
    const time = parseTimeValue(nextTimeText, locale);
    if (!time) {
      return false;
    }

    const date = parseDateValue(selectedValue) ?? new Date();
    date.setUTCHours(...time);
    const nextValue = normalizeToUtc(date, true);
    commitValue(nextValue);
    return true;
  };

  useEffect(() => {
    updateDate(value);
  }, [updateDate, value]);

  const inputProps = {
    ...props,
    type: 'text' as const,
    value: text,
    autoComplete: 'off',
    disabled,

    ref: inputRef,
    onChange: (event: ChangeEvent<HTMLInputElement>) => {
      const nextText = event.currentTarget.value;
      setText(nextText);

      if (showTime) {
        const nextValue = parseDisplayDate(nextText, locale, true);
        if (nextValue) {
          commitValue(nextValue);
        }
      }
    },
    onBlur: (event: FocusEvent<HTMLInputElement>) => {
      const parsed = parseDisplayDate(
        event.currentTarget.value,
        locale,
        showTime,
      );
      if (parsed && selectedValue !== parsed) {
        commitValue(parsed);
      } else if (!parsed) {
        updateDate();
        onChange?.('');
      }

      onBlur?.(event);
    },
  };

  return (
    <Popover open={open} onOpenChange={setOpen}>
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

      <PopoverContent className="w-fit p-1" align="start">
        <Calendar
          mode="single"
          month={month}
          onMonthChange={setMonth}
          selected={selected}
          onSelect={(date) => {
            if (!date) return;

            const currentDate = parseDateValue(selectedValue);
            const nextDate = new Date(
              Date.UTC(
                date.getFullYear(),
                date.getMonth(),
                date.getDate(),
                currentDate?.getUTCHours() ?? 0,
                currentDate?.getUTCMinutes() ?? 0,
                currentDate?.getUTCSeconds() ?? 0,
              ),
            );
            commitValue(normalizeToUtc(nextDate, showTime));
            if (!showTime) {
              setOpen(false);
            }
          }}
        />

        {showTime && (
          <input
            ref={timeMask}
            type="text"
            value={timeText}
            placeholder={t('AxiomBase:Time')}
            aria-label="Time"
            disabled={disabled}
            className="mx-2 mb-1 -mt-1 h-9 max-w-50 rounded-md border border-input bg-background px-3 text-sm"
            onChange={(event) => {
              setTimeText(event.currentTarget.value);
              commitTime(event.currentTarget.value);
            }}
            onBlur={() => {
              if (!commitTime(timeText)) {
                updateDate();
                onChange?.('');
              }
            }}
          />
        )}
      </PopoverContent>
    </Popover>
  );
}
