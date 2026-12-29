import { useEffect } from 'react';

import { FormProvider, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';

import { createKiotaAdapter, useTranslation } from '@axiomframework/react-core';
import { FormField } from '@axiomframework/react-components';
import {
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
  Input,
  toast,
} from '@axiomframework/react-theme/components';
import {
  type FeatureSetDto,
  type FeatureSetCreateUpdateDto,
  createApiClient,
} from '@axiomframework/react-feature-management/proxy';

const schema = z.object({
  name: z.string().trim().min(2),
});

type FormValues = z.infer<typeof schema>;
type Props = {
  open: boolean;
  featureSet: FeatureSetDto | null;
  onOpenChange: (open: boolean) => void;
  onSaved: () => void;
};

export default function FeatureSetDialog({
  open,
  featureSet,
  onOpenChange,
  onSaved,
}: Props) {
  const t = useTranslation();
  const isEdit = Boolean(featureSet?.id);

  const form = useForm<FormValues>({
    resolver: zodResolver(schema),
    mode: 'onSubmit',
  });
  const { register, handleSubmit, reset } = form;

  useEffect(() => {
    if (!open) {
      return;
    }

    if (!featureSet?.id) {
      reset({ name: '' });
      return;
    }

    let cancelled = false;
    fetchFeatureSet(featureSet.id)
      .then((fetched) => {
        if (!cancelled) {
          reset({ name: fetched?.name ?? featureSet.name ?? '' });
        }
      })
      .catch(() => {
        if (!cancelled) {
          reset({ name: featureSet.name ?? '' });
        }
      });

    return () => {
      cancelled = true;
    };
  }, [open, featureSet, reset]);

  async function onSubmit(values: FormValues) {
    try {
      if (featureSet?.id) {
        await updateFeatureSet(featureSet.id, values);
        toast.add({
          type: 'success',
          title: t('AxiomBase:Success'),
          description: t('AxiomBase:UpdatedSuccessfully'),
        });
      } else {
        await createFeatureSet(values);
        toast.add({
          type: 'success',
          title: t('AxiomBase:Success'),
          description: t('AxiomBase:CreatedSuccessfully'),
        });
      }

      onOpenChange(false);
      onSaved();
    } catch {}
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>
            {isEdit ? t('Axiom.Feature:EditSet') : t('Axiom.Feature:CreateSet')}
          </DialogTitle>
          <DialogDescription>
            {isEdit
              ? t('Axiom.Feature:EditSetDescription')
              : t('Axiom.Feature:EditSetDescription')}
            .
          </DialogDescription>
        </DialogHeader>

        <FormProvider {...form}>
          <form onSubmit={handleSubmit(onSubmit)} className="grid gap-4">
            <FieldGroup>
              <FormField<FormValues> name="name" Container={Field}>
                <FieldLabel htmlFor="name">{t('Axiom.Feature:Name')}</FieldLabel>
                <Input
                  {...register('name')}
                  id="name"
                  placeholder="Name"
                  autoFocus
                  autoComplete="off"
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

let client: ReturnType<typeof createApiClient> | undefined;

function getClient() {
  return (client ??= createApiClient(createKiotaAdapter('Feature')));
}
function fetchFeatureSet(id: string) {
  return getClient().api.featureManagement.sets.byId(id).get();
}
function createFeatureSet(input: FeatureSetCreateUpdateDto) {
  return getClient().api.featureManagement.sets.post(input);
}
function updateFeatureSet(id: string, input: FeatureSetCreateUpdateDto) {
  return getClient().api.featureManagement.sets.byId(id).put(input);
}
