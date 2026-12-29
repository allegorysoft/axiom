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
  DialogTitle,
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
  Sidebar,
  SidebarContent,
  SidebarHeader,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarProvider,
  Skeleton,
  toast,
} from '@axiomframework/react-theme/components';
import {
  createApiClient,
  type FeatureValueOutputDto,
} from '@axiomframework/react-feature-management/proxy';
import { HugeiconsIcon } from '@hugeicons/react';
import { SearchIcon, XIcon } from '@hugeicons/core-free-icons';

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
  const [query, setQuery] = useState('');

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

  const activeTabItem = tabs.find((tab) => tab.title === activeTab);
  const Content = activeTabItem?.component
    ? (activeTabItem.component as unknown as ComponentType<{ name: string }>)
    : undefined;

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        className="flex h-[min(760px,90dvh)] flex-col max-w-[calc(100%-1rem)] gap-0 overflow-hidden bg-background p-0 sm:max-w-5xl"
        showCloseButton={false}
      >
        <DialogTitle className="sr-only">
          {t('Axiom.Feature:Features')} - {identifierTitle}
        </DialogTitle>
        <DialogDescription className="sr-only">
          {identifierName === 'F'
            ? t('Axiom.Feature:Set')
            : t('Axiom.Feature:Tenant')}
        </DialogDescription>

        <FormProvider {...form}>
          <form
            onSubmit={form.handleSubmit(onSubmit)}
            className="flex min-h-0 flex-1 flex-col"
          >
            <SidebarProvider className="min-h-0 flex-1 flex-col items-stretch md:flex-row">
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

              <Sidebar
                collapsible="none"
                className="h-auto w-full shrink-0 md:h-full md:w-60 border-b md:border-r md:border-b-0"
              >
                <SidebarHeader className="gap-1 p-3">
                  <div className="-mx-3 hidden items-center gap-3 border-b px-3 pb-1 md:flex">
                    <div className="min-w-0">
                      <p className="truncate text-base font-semibold">
                        {identifierName === 'F'
                          ? t('Axiom.Feature:Set')
                          : t('Axiom.Feature:Tenant')}
                      </p>
                      <p className="mt-0.5 truncate text-sm text-muted-foreground">
                        {identifierTitle}
                      </p>
                    </div>
                  </div>

                  <InputGroup className="mt-2">
                    <InputGroupInput
                      aria-label="Search features"
                      placeholder={t('AxiomBase:Search')}
                      value={query}
                      onChange={(event) => setQuery(event.target.value)}
                    />
                    <InputGroupAddon>
                      <HugeiconsIcon icon={SearchIcon} strokeWidth={2} />
                    </InputGroupAddon>
                  </InputGroup>
                </SidebarHeader>

                <SidebarContent className="max-h-[40dvh] px-3 pb-3 pt-0 [scrollbar-color:var(--muted-foreground)_transparent] [scrollbar-width:thin] md:max-h-none">
                  {tabs.length === 0 ? (
                    <p className="px-2 py-1 text-muted-foreground">
                      {t('AxiomBase:NoRecordFound')}
                    </p>
                  ) : (
                    <SidebarMenu className="gap-1">
                      {tabs.map((tab) => {
                        const isActive = tab.title === activeTab;

                        return (
                          <SidebarMenuItem key={tab.title}>
                            <SidebarMenuButton
                              type="button"
                              isActive={isActive}
                              aria-current={isActive}
                              onClick={() => setActiveTab(tab.title)}
                              className="h-10 gap-3 px-3"
                            >
                              {tab.icon}
                              <span>{t(tab.title)}</span>
                              {tab.badge}
                            </SidebarMenuButton>
                          </SidebarMenuItem>
                        );
                      })}
                    </SidebarMenu>
                  )}
                </SidebarContent>
              </Sidebar>

              <div className="flex min-h-0 min-w-0 flex-1 flex-col">
                <DialogContentHeader />

                <section
                  key={activeTabItem?.title ?? 'empty'}
                  aria-label={activeTabItem?.title}
                  className="min-h-0 min-w-0 flex-1 overflow-y-auto px-4 py-4 md:px-4 md:py-4"
                >
                  {isEmpty || !activeTabItem || !Content ? (
                    <p className="flex h-full items-center justify-center text-center text-muted-foreground">
                      {t('AxiomBase:NoRecordFound')}
                    </p>
                  ) : (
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
                      <Content
                        key={activeTabItem.title}
                        name={activeTabItem.title}
                      />
                    </Suspense>
                  )}
                </section>
              </div>
            </SidebarProvider>

            <DialogFooter className="mx-0 mb-0 shrink-0 flex-row items-center justify-end p-2">
              <DialogClose
                render={
                  <Button type="button" variant="outline" className="h-9" />
                }
              >
                {t('AxiomBase:Cancel')}
              </DialogClose>
              <Button type="submit" className="h-9">
                {t('AxiomBase:Save')}
              </Button>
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
function DialogContentHeader() {
  const t = useTranslation();
  // const { isMobile } = useSidebar();
  // const { activeGroup, activeTab } = useSettingsDialog();

  return (
    <header className="flex shrink-0 items-center border-b px-3 py-4">
      {/* {isMobile && <SidebarTrigger />} */}

      <span className="text-lg">{t('Axiom.Feature:Features')}</span>

      <DialogClose
        aria-label="Close settings"
        render={
          <Button variant="ghost" size="icon" className="ml-auto shrink-0" />
        }
      >
        <HugeiconsIcon icon={XIcon} strokeWidth={2} />
      </DialogClose>
    </header>
  );
}
