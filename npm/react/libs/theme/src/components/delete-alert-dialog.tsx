import { HugeiconsIcon } from '@hugeicons/react';
import { Delete02Icon } from '@hugeicons/core-free-icons';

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

export function AxiomDeleteAlertDialog({
  open,
  name,
  onOpenChange,
  onDelete,
}: {
  open: boolean;
  name?: string | null | undefined;
  onOpenChange: (open: boolean) => void;
  onDelete: () => Promise<void> | void;
}) {
  const t = useTranslation();

  async function handleDelete() {
    try {
      await onDelete();
      onOpenChange(false);
    } catch {}
  }

  return (
    <AlertDialog
      open={open}
      onOpenChange={(open: boolean) => onOpenChange(open)}
    >
      <AlertDialogContent size="sm">
        <AlertDialogHeader>
          <AlertDialogMedia className="bg-destructive/10 text-destructive dark:bg-destructive/20 dark:text-destructive">
            <HugeiconsIcon icon={Delete02Icon} aria-hidden="true" />
          </AlertDialogMedia>
          <AlertDialogTitle>{t('AxiomBase:AreYouSure')}</AlertDialogTitle>
          <AlertDialogDescription>
            {t('AxiomBase:DeleteConfirmation', { name: name ?? '' })}
          </AlertDialogDescription>
        </AlertDialogHeader>

        <AlertDialogFooter>
          <AlertDialogCancel variant="outline">
            {t('AxiomBase:Cancel')}
          </AlertDialogCancel>
          <AlertDialogAction variant="destructive" onClick={handleDelete}>
            {t('AxiomBase:Delete')}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
