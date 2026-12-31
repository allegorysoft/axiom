import { HugeiconsIcon } from '@hugeicons/react';
import { Delete02Icon } from '@hugeicons/core-free-icons';

import { useTranslation } from '@axiomframework/react-core';

import { AxiomAlertDialog } from './axiom-alert-dialog';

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

  return (
    <AxiomAlertDialog
      open={open}
      onOpenChange={onOpenChange}
      onConfirm={onDelete}
      icon={<HugeiconsIcon icon={Delete02Icon} aria-hidden="true" />}
      mediaClassName="bg-destructive/10 text-destructive dark:bg-destructive/20 dark:text-destructive"
      description={t('AxiomBase:DeleteConfirmation', { name: name ?? '' })}
      confirmText={t('AxiomBase:Delete')}
      confirmVariant="destructive"
    />
  );
}
