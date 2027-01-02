import { useEffect, useRef, useState } from 'react';
import { zodResolver } from '@hookform/resolvers/zod';
import { Controller, FormProvider, useForm } from 'react-hook-form';
import z from 'zod';

import { FormField } from '@axiomframework/react-components';
import { createKiotaAdapter, useLocalizer } from '@axiomframework/react-core';
import {
  type FeatureSetDto,
  createApiClient,
  FeatureSetAssignmentDto,
} from '@axiomframework/react-feature-management/proxy';
import {
  Button,
  AxiomDateInput,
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
  featureSetId: z.string().trim().length(36, 'Axiom.Feature:SelectFeatureSet'),
  start: z.string().trim().nonempty().nonoptional(),
  end: z.string().trim(),
});

type FormValues = z.infer<typeof schema>;
type Props = {
  open: boolean;
  onOpenChange: (open: boolean) => void;

  tenant: { id: string; name: string };
  onSaved: () => void;
};

export function SelectFeatureSetDialog({
  open,
  onOpenChange,

  tenant,
  onSaved,
}: Props) {
  const t = useTranslation();
  const [sets, setSets] = useState<FeatureSetDto[]>([]);
  const clientRef = useRef<ReturnType<typeof createApiClient> | null>(null);
  const form = useForm<FormValues>({
    defaultValues: { featureSetId: '', start: '', end: '' },
    resolver: zodResolver(schema),
    mode: 'onSubmit',
  });
  const { control, handleSubmit, reset } = form;

  useEffect(() => {
    if (!open) {
      reset();
      return;
    }

    const client = createApiClient(createKiotaAdapter('Feature'));
    clientRef.current = client;
    client.api.featureManagement.sets
      .get()
      .then((response) => setSets(response ?? []));
  }, [open]);

  async function onSubmit(values: FormValues) {
    if (!clientRef.current) {
      return;
    }

    const input: FeatureSetAssignmentDto = {
      featureSetId: values.featureSetId,
      start: values.start as unknown as Date,
      end: values.end as unknown as Date,
    };

    console.log(input);
    console.log(tenant);

    // await clientRef.current.api.featureManagement.sets.assignment
    //   .byTenantId(tenant.id)
    //   .post(input);

    toast.add({
      type: 'success',
      title: t('AxiomBase:Success'),
      description: t('Axiom.Feature:AssignedSuccessfully'),
    });
    onOpenChange(false);
    onSaved();
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{t('Axiom.Feature:SelectFeatureSet')}</DialogTitle>
          <DialogDescription>
            {t('Axiom.Feature:SelectFeatureSetDescription', [tenant.name])}
          </DialogDescription>
        </DialogHeader>

        <FormProvider {...form}>
          <form onSubmit={handleSubmit(onSubmit)} className="grid gap-4">
            <FieldGroup>
              <FormField<FormValues> name="featureSetId" Container={Field}>
                <FieldLabel htmlFor="featureSetId">
                  {t('Axiom.Feature:FeatureSet')}
                </FieldLabel>
                <Controller
                  name="featureSetId"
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
                        id="featureSetId"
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

              <FormField<FormValues> name="start" Container={Field}>
                  <FieldLabel htmlFor="start">
                    {t('AxiomBase:StartDate')}
                  </FieldLabel>
                  <Controller
                    name="start"
                    control={control}
                    render={({ field }) => (
                      <AxiomDateInput
                        ref={field.ref}
                        id="start"
                        name={field.name}
                        value={field.value}
                        onChange={(value) => field.onChange(value)}
                        onBlur={field.onBlur}
                        showTime={true}
                        placeholder={t('AxiomBase:StartDate')}
                      />
                    )}
                  />
                </FormField>

                <FormField<FormValues> name="end" Container={Field}>
                  <FieldLabel htmlFor="end">
                    {t('AxiomBase:EndDate')}
                  </FieldLabel>
                  <Controller
                    name="end"
                    control={control}
                    render={({ field }) => (
                      <AxiomDateInput
                        ref={field.ref}
                        id="end"
                        name={field.name}
                        value={field.value}
                        onChange={(value) => field.onChange(value)}
                        onBlur={field.onBlur}
                        showTime={true}
                        placeholder={t('AxiomBase:EndDate')}
                      />
                    )}
                  />
                </FormField>
            </FieldGroup>

            <DialogFooter>
              <DialogClose render={<Button type="button" variant="outline" />}>
                {t('AxiomBase:Cancel')}
              </DialogClose>
              <Button type="submit">{t('AxiomBase:Save')}</Button>
            </DialogFooter>
          </form>
        </FormProvider>
      </DialogContent>
    </Dialog>
  );
}
