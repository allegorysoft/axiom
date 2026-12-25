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
} from '@axiomframework/react-theme/components';
import {
  FeatureSetCreateUpdateDto,
  type FeatureSetDto,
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

export function FeatureSetDialog({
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
      } else {
        await createFeatureSet(values);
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
            {isEdit ? t('AxiomFeature:EditSet') : t('AxiomFeature:CreateSet')}
          </DialogTitle>
          <DialogDescription>
            {isEdit
              ? t('AxiomFeature:EditSetDescription')
              : t('AxiomFeature:EditSetDescription')}
            .
          </DialogDescription>
        </DialogHeader>

        <FormProvider {...form}>
          <form onSubmit={handleSubmit(onSubmit)} className="grid gap-4">
            <FieldGroup>
              <FormField<FormValues> name="name" Container={Field}>
                <FieldLabel htmlFor="name">{t('AxiomFeature:Name')}</FieldLabel>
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
                Cancel
              </DialogClose>
              <Button type="submit">Save</Button>
            </DialogFooter>
          </form>
        </FormProvider>
      </DialogContent>
    </Dialog>
  );
}

function fetchFeatureSet(id: string) {
  const client = createApiClient(createKiotaAdapter('Feature'));
  return client.api.featureManagement.sets.byId(id).get();
}

function createFeatureSet(input: FeatureSetCreateUpdateDto) {
  const client = createApiClient(createKiotaAdapter('Feature'));
  return client.api.featureManagement.sets.post(input);
}

function updateFeatureSet(id: string, input: FeatureSetCreateUpdateDto) {
  const client = createApiClient(createKiotaAdapter('Feature'));
  return client.api.featureManagement.sets.byId(id).put(input);
}
