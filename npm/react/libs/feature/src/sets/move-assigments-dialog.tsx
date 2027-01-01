import { useEffect, useRef, useState } from 'react';
import { zodResolver } from '@hookform/resolvers/zod';
import { HugeiconsIcon } from '@hugeicons/react';
import { ArrowLeftRight } from '@hugeicons/core-free-icons';
import { Controller, FormProvider, useForm } from 'react-hook-form';
import z from 'zod';

import { FormField } from '@axiomframework/react-components';
import { createKiotaAdapter } from '@axiomframework/react-core';
import {
  createApiClient,
  type FeatureSetDto,
} from '@axiomframework/react-feature-management/proxy';
import {
  AxiomAlertDialog,
  Button,
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  Field,
  FieldGroup,
  FieldLabel,
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
  toast,
} from '@axiomframework/react-theme/components';
import { useTranslation } from '@axiomframework/react-core';

const schema = z.object({
  destinationId: z
    .string()
    .trim()
    .length(36, 'Axiom.Feature:SelectDestinationFeatureSet'),
});

type FormValues = z.infer<typeof schema>;
type Props = {
  open: boolean;
  featureSet: FeatureSetDto | null;
  onOpenChange: (open: boolean) => void;
  onSaved: () => void;
};

export default function MoveAssigmentsDialog({
  open,
  featureSet,
  onOpenChange,
  onSaved,
}: Props) {
  const t = useTranslation();
  const [sets, setSets] = useState<FeatureSetDto[]>([]);
  const [confirmOpen, setConfirmOpen] = useState(false);
  const clientRef = useRef<ReturnType<typeof createApiClient> | null>(null);
  const form = useForm<FormValues>({
    resolver: zodResolver(schema),
    mode: 'onSubmit',
    defaultValues: { destinationId: '' },
  });
  const { control, handleSubmit, reset, getValues, watch } = form;

  useEffect(() => {
    if (!open) {
      reset();
      setConfirmOpen(false);
      return;
    }

    const client = createApiClient(createKiotaAdapter('Feature'));
    clientRef.current = client;
    client.api.featureManagement.sets
      .get()
      .then((response) =>
        setSets((response ?? []).filter((set) => set.id !== featureSet?.id)),
      );
  }, [open, featureSet?.id]);

  function onSubmit() {
    setConfirmOpen(true);
  }

  async function confirmMove() {
    const destinationId = getValues('destinationId');

    if (!featureSet?.id || !clientRef.current || !destinationId) {
      return;
    }

    await clientRef.current.api.featureManagement.sets
      .byId(featureSet.id)
      .moveAssignees.byDestinationId(destinationId)
      .post();

    toast.add({
      type: 'success',
      title: t('AxiomBase:Success'),
      description: t('AxiomBase:UpdatedSuccessfully'),
    });
    onOpenChange(false);
    onSaved();
  }

  const destinationSet = sets.find((set) => set.id === watch('destinationId'));

  return (
    <>
      <Dialog open={open} onOpenChange={onOpenChange}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>{t('Axiom.Feature:MoveAssignments')}</DialogTitle>
            <DialogDescription>
              {t('Axiom.Feature:MoveAssignmentsDescription', [
                featureSet?.name ?? '',
              ])}
            </DialogDescription>
          </DialogHeader>

          <FormProvider {...form}>
            <form onSubmit={handleSubmit(onSubmit)} className="grid gap-4">
              <FieldGroup>
                <FormField<FormValues> name="destinationId" Container={Field}>
                  <FieldLabel htmlFor="destinationId">
                    {t('Axiom.Feature:DestinationFeatureSet')}
                  </FieldLabel>
                  <Controller
                    name="destinationId"
                    control={control}
                    render={({ field }) => (
                      <Select
                        items={sets.map((set) => ({
                          label: set.name ?? '',
                          value: set.id ?? '',
                        }))}
                        value={field.value}
                        onValueChange={(value) => field.onChange(value ?? '')}
                      >
                        <SelectTrigger
                          id="destinationId"
                          className="w-full"
                          autoFocus
                        >
                          <SelectValue />
                        </SelectTrigger>
                        <SelectContent>
                          {sets.map((set) => (
                            <SelectItem key={set.id} value={set.id ?? ''}>
                              {set.name}
                            </SelectItem>
                          ))}
                        </SelectContent>
                      </Select>
                    )}
                  />
                </FormField>
              </FieldGroup>

              <DialogFooter>
                <DialogClose
                  render={<Button type="button" variant="outline" />}
                >
                  {t('AxiomBase:Cancel')}
                </DialogClose>
                <Button type="submit">{t('AxiomBase:Save')}</Button>
              </DialogFooter>
            </form>
          </FormProvider>
        </DialogContent>
      </Dialog>

      <AxiomAlertDialog
        open={confirmOpen}
        onOpenChange={setConfirmOpen}
        onConfirm={confirmMove}
        icon={<HugeiconsIcon icon={ArrowLeftRight} aria-hidden="true" />}
        description={t('Axiom.Feature:MoveAssignmentsConfirmation', [
          featureSet?.name ?? '',
          destinationSet?.name ?? '',
        ])}
        confirmText={t('Axiom.Feature:MoveAssignments')}
      />
    </>
  );
}
