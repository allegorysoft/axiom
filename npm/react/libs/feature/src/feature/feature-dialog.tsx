import { Suspense, useEffect, useState, type ComponentType } from 'react';

import { FormProvider, useForm } from 'react-hook-form';
import { isUntypedNode } from '@microsoft/kiota-abstractions';

import {
  createKiotaAdapter,
  useFeatureTabItems,
  useTranslation,
} from '@axiomframework/react-core';
import {
  Button,
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
  Skeleton,
  Tabs,
  TabsContent,
  TabsList,
  TabsTrigger,
  toast,
} from '@axiomframework/react-theme/components';
import {
  createApiClient,
  type FeatureValueOutputDto,
} from '@axiomframework/react-feature-management/proxy';

type FormValues = Record<string, unknown>;
type Props = {
  open: boolean;
  onOpenChange: (open: boolean) => void;

  identifierTitle: string;
  identifierName: string;
  identifierKey: string;
};

export function FeaturesDialog({
  open,
  onOpenChange,

  identifierTitle,
  identifierName,
  identifierKey,
}: Props) {
  const t = useTranslation();
  const tabs = useFeatureTabItems();

  const [activeTab, setActiveTab] = useState<string>();
  const [featureValues, setFeatureValues] = useState<
    FeatureValueOutputDto | undefined
  >();

  const form = useForm<FormValues>({ defaultValues: {} });

  useEffect(() => {
    if (!open) {
      return;
    }

    let cancelled = false;

    setActiveTab(
      tabs.find((tab) => tab.title === activeTab)?.title ?? tabs[0]?.title,
    );

    fetchFeatureValues(identifierName, identifierKey)
      .then((response) => {
        if (!cancelled) {
          setFeatureValues(response ?? { values: [] });
        }
      })
      .catch(() => {
        if (!cancelled) {
          setFeatureValues({ values: [] });
        }
      });

    return () => {
      cancelled = true;
    };
  }, [open, identifierName, identifierKey]);

  useEffect(() => {
    if (!featureValues?.values) {
      return;
    }

    const values: FormValues = {};

    for (const item of featureValues.values) {
      if (!item.name) {
        continue;
      }

      values[item.name] = unwrapUntypedNode(item.value?.getValue());
    }

    form.reset(values);
  }, [featureValues, form]);

  async function onSubmit(values: FormValues) {
    const items: Array<{ name: string; value: unknown }> = [];

    for (const item of featureValues?.values || []) {
      if (!item.name) {
        continue;
      }

      items.push({ name: item.name, value: values[item.name] });
    }

    try {
      await patchFeatureValues(identifierName, identifierKey, items);
      toast.add({
        type: 'success',
        title: t('AxiomBase:Success'),
        description: t('AxiomBase:UpdatedSuccessfully'),
      });
      onOpenChange(false);
    } catch {}
  }

  const isEmpty = tabs.length === 0 || featureValues?.values?.length === 0;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="flex h-dvh flex-col max-sm:max-w-none sm:h-auto sm:max-w-2xl">
        <DialogHeader className="shrink-0">
          <DialogTitle>
            {t('Axiom.Feature:Features')} - {identifierTitle}
          </DialogTitle>
          <DialogDescription>
            {identifierName === 'F'
              ? t('Axiom.Feature:Set')
              : t('Axiom.Feature:Tenant')}
          </DialogDescription>
        </DialogHeader>

        <FormProvider {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className="contents">
            <Tabs
              orientation="vertical"
              value={activeTab ?? ''}
              onValueChange={(active) => setActiveTab(active)}
              className="min-h-0 flex-1 items-start gap-2 max-sm:flex-col max-sm:items-stretch"
            >
              <div className={isEmpty ? 'hidden' : 'w-full sm:hidden'}>
                <Select
                  items={tabs.map((tab) => ({
                    label: t(tab.title),
                    value: tab.title,
                  }))}
                  value={activeTab}
                  onValueChange={(value) => {
                    if (value) {
                      setActiveTab(value);
                    }
                  }}
                >
                  <SelectTrigger
                    aria-label={t('Axiom.Feature:Features')}
                    className="w-full"
                  >
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    {tabs.map((tab) => (
                      <SelectItem key={tab.title} value={tab.title}>
                        {t(tab.title)}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>

              <TabsList className="max-h-full w-50 overflow-y-auto max-sm:hidden">
                {tabs.length === 0 ? (
                  <span className="px-2 py-1 text-muted-foreground">
                    {t('AxiomBase:NoRecordFound')}
                  </span>
                ) : (
                  tabs.map((tab) => (
                    <TabsTrigger key={tab.title} value={tab.title}>
                      {tab.icon}
                      {t(tab.title)}
                      {tab.badge}
                    </TabsTrigger>
                  ))
                )}
              </TabsList>

              {isEmpty ? (
                <TabsContent
                  value={activeTab ?? ''}
                  className="min-h-0 min-w-0 flex-1 overflow-y-auto rounded border border-dashed px-2 py-2 sm:h-[min(30rem,calc(100dvh-10rem))]"
                >
                  <p className="flex h-full items-center justify-center text-center text-muted-foreground">
                    {t('AxiomBase:NoRecordFound')}
                  </p>
                </TabsContent>
              ) : (
                tabs.map((tab) => {
                  const Content = tab.component as unknown as ComponentType<{
                    name: string;
                  }>;

                  return (
                    <TabsContent
                      key={tab.title}
                      value={tab.title}
                      className="min-h-0 min-w-0 flex-1 overflow-y-auto rounded border border-dashed px-2 py-2 sm:h-[min(30rem,calc(100dvh-10rem))]"
                    >
                      <Suspense
                        fallback={
                          <div
                            role="status"
                            aria-live="polite"
                            className="space-y-3"
                          >
                            <span className="sr-only">Loading…</span>
                            <Skeleton className="h-4 w-1/3" />
                            <Skeleton className="h-3 w-2/3 bg-muted/70" />
                            <Skeleton className="h-20 w-full rounded-lg border bg-muted/40" />
                          </div>
                        }
                      >
                        <Content key={tab.title} name={tab.title} />
                      </Suspense>
                    </TabsContent>
                  );
                })
              )}
            </Tabs>

            <DialogFooter className="shrink-0">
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
let adapter: ReturnType<typeof createKiotaAdapter> | undefined;

function fetchFeatureValues(identifierName: string, identifierKey: string) {
  return featureValues(identifierName).get({
    queryParameters: { identifierKey },
  });
}

async function patchFeatureValues(
  identifierName: string,
  identifierKey: string,
  values: Array<{ name: string; value: unknown }>,
) {
  const { adapter } = getFeatureClient();
  const requestInfo = featureValues(identifierName).toPatchRequestInformation(
    { values: [] },
    { queryParameters: { identifierKey } },
  );

  requestInfo.setStreamContent(
    new TextEncoder().encode(JSON.stringify({ values })).buffer as ArrayBuffer,
    'application/json',
  );

  await adapter.sendPrimitive(requestInfo, 'ArrayBuffer', undefined);
}

function featureValues(identifierName: string) {
  return getFeatureClient().client.api.featureManagement.values.byIdentifierName(
    identifierName,
  );
}

function getFeatureClient() {
  adapter ??= createKiotaAdapter('Feature');
  client ??= createApiClient(adapter);

  return { adapter, client };
}

export function unwrapUntypedNode(value: unknown): unknown {
  if (isUntypedNode(value)) {
    return unwrapUntypedNode(value.getValue());
  }

  if (Array.isArray(value)) {
    return value.map((item) => unwrapUntypedNode(item));
  }

  if (value !== null && typeof value === 'object') {
    return Object.fromEntries(
      Object.entries(value).map(([key, item]) => [
        key,
        unwrapUntypedNode(item),
      ]),
    );
  }

  return value;
}
