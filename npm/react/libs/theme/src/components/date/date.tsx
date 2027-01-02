import {
  type ChangeEvent,
  type FocusEvent,
  useCallback,
  useEffect,
  useState,
} from 'react';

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
  getDatePlaceholder,
  normalizeToUtc,
  parseDisplayDate,
  toCalendarDate,
} from './date-utils';
import { getBrowserLocale, useDateMask } from './date-mask';

export function AxiomDateInput({
  ref,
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
  const [selectedValue, setSelectedValue] = useState(value);
  const [month, setMonth] = useState(
    () => toCalendarDate(value ?? '') ?? new Date(),
  );
  const selected = selectedValue ? toCalendarDate(selectedValue) : undefined;
  const updateDate = useCallback(
    (nextValue?: string) => {
      const nextDate = nextValue ? toCalendarDate(nextValue) : undefined;
      setText(formatDateValue(nextValue, locale));
      setSelectedValue(nextDate ? nextValue : undefined);

      if (nextDate) {
        setMonth(nextDate);
      }
    },
    [locale],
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

  useEffect(() => {
    updateDate(value);
  }, [updateDate, value]);

  const inputProps = {
    ...props,
    type: 'text' as const,
    value: text,
    placeholder: placeholder ?? getDatePlaceholder(locale),
    autoComplete: 'off',
    disabled,

    ref: inputRef,
    onChange: (event: ChangeEvent<HTMLInputElement>) =>
      setText(event.currentTarget.value),
    onBlur: (event: FocusEvent<HTMLInputElement>) => {
      const parsed = parseDisplayDate(event.currentTarget.value, locale);
      if (parsed) {
        updateDate(parsed);
        onChange?.(parsed);
      } else {
        updateDate();
        onChange?.('');
      }

      onBlur?.(event);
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
          month={month}
          onMonthChange={setMonth}
          selected={selected}
          onSelect={(date) => {
            if (!date) {
              return;
            }
            const nextValue = normalizeToUtc(
              new Date(
                Date.UTC(date.getFullYear(), date.getMonth(), date.getDate()),
              ),
            );
            updateDate(nextValue);
            onChange?.(nextValue);
            setOpen(false);
          }}
        />
      </PopoverContent>
    </Popover>
  );
}
