import type { ComponentProps, ReactNode } from 'react';

import { useTranslation } from '@axiomframework/react-core';

import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogMedia,
  AlertDialogTitle,
} from './ui/alert-dialog';

type AxiomAlertDialogFooterProps = {
  onConfirm: () => Promise<void> | void;
  confirmText?: ReactNode;
  cancelText?: ReactNode;
  confirmVariant?: ComponentProps<typeof AlertDialogAction>['variant'];
};

function AxiomAlertDialogFooter({
  onConfirm,
  confirmText,
  cancelText,
  confirmVariant,
}: AxiomAlertDialogFooterProps) {
  const t = useTranslation();

  return (
    <AlertDialogFooter>
      <AlertDialogCancel variant="outline">
        {cancelText ?? t('AxiomBase:Cancel')}
      </AlertDialogCancel>
      <AlertDialogAction variant={confirmVariant} onClick={onConfirm}>
        {confirmText}
      </AlertDialogAction>
    </AlertDialogFooter>
  );
}

export function AxiomAlertDialog({
  open,
  onOpenChange,
  onConfirm,
  title,
  description,
  icon,
  mediaClassName,
  confirmText,
  cancelText,
  confirmVariant,
  children,
}: {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onConfirm: () => Promise<void> | void;
  title?: ReactNode;
  description?: ReactNode;
  icon?: ReactNode;
  mediaClassName?: string;
  confirmText?: ReactNode;
  cancelText?: ReactNode;
  confirmVariant?: ComponentProps<typeof AlertDialogAction>['variant'];
  children?: ReactNode;
}) {
  const t = useTranslation();

  async function handleConfirm() {
    try {
      await onConfirm();
      onOpenChange(false);
    } catch {}
  }

  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent size="sm">
        <AlertDialogHeader>
          {icon && (
            <AlertDialogMedia className={mediaClassName}>
              {icon}
            </AlertDialogMedia>
          )}
          <AlertDialogTitle>
            {title ?? t('AxiomBase:AreYouSure')}
          </AlertDialogTitle>
          {description && (
            <AlertDialogDescription>{description}</AlertDialogDescription>
          )}
        </AlertDialogHeader>

        {children}

        <AxiomAlertDialogFooter
          onConfirm={handleConfirm}
          confirmText={confirmText}
          cancelText={cancelText}
          confirmVariant={confirmVariant}
        />
      </AlertDialogContent>
    </AlertDialog>
  );
}
