import { Suspense, useEffect, useState, type ComponentType } from 'react';

import { FormProvider, useForm } from 'react-hook-form';
import { HugeiconsIcon } from '@hugeicons/react';
import { SearchIcon, XIcon } from '@hugeicons/core-free-icons';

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
  DialogFooter,
  InputGroup,
  InputGroupAddon,
  InputGroupInput,
  Sidebar,
  SidebarContent,
  SidebarHeader,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarProvider,
  SidebarTrigger,
  Skeleton,
  toast,
  useSidebar,
} from '@axiomframework/react-theme/components';
import {
  createApiClient,
  type FeatureValueOutputDto,
} from '@axiomframework/react-feature-management/proxy';

import { unwrapUntypedNode } from './utils';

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

  const form = useForm<FormValues>({ defaultValues: {} });
  const [query, setQuery] = useState('');
  const [activeTab, setActiveTab] = useState<string>();
  const [featureValues, setFeatureValues] = useState<
    FeatureValueOutputDto | undefined
  >();

  useEffect(() => {
    if (!open) {
      return;
    }

    const controller = new AbortController();

    setActiveTab(
      tabs.find((tab) => tab.title === activeTab)?.title ?? tabs[0]?.title,
    );

    fetchFeatureValues(identifierName, identifierKey)
      .then((response) => {
        if (!controller.signal.aborted) {
          setFeatureValues(response ?? { values: [] });
        }
      })
      .catch(() => {
        if (!controller.signal.aborted) {
          setFeatureValues({ values: [] });
        }
      });

    return () => {
      controller.abort();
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
        className="bg-background h-full sm:h-[min(760px,90dvh)] max-w-full sm:max-w-5xl flex flex-col overflow-hidden p-0"
        showCloseButton={false}
      >
        <FormProvider {...form}>
          <form
            onSubmit={form.handleSubmit(onSubmit)}
            className="flex min-h-0 flex-1 flex-col"
          >
            <SidebarProvider className="min-h-0 flex-1 flex-col items-stretch md:flex-row">
              <FeatureSidebar
                identifierName={identifierName}
                tabs={tabs}
                activeTab={activeTab}
                onTabSelect={setActiveTab}
                query={query}
                onQueryChange={setQuery}
              />

              <div className="flex flex-1 flex-col min-h-0 min-w-0">
                <DialogContentHeader title={identifierTitle} />

                <section
                  key={activeTabItem?.title ?? 'empty'}
                  aria-label={activeTabItem?.title}
                  className="min-h-0 min-w-0 flex-1 overflow-y-auto p-4"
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

            <DialogFooter className="m-0 shrink-0 flex-row items-center justify-end p-2">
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

type FeatureTab = ReturnType<typeof useFeatureTabItems>[number];

function FeatureSidebar({
  identifierName,
  tabs,
  activeTab,
  onTabSelect,
  query,
  onQueryChange,
}: {
  identifierName: string;
  tabs: FeatureTab[];
  activeTab?: string;
  onTabSelect: (title: string) => void;
  query: string;
  onQueryChange: (query: string) => void;
}) {
  const t = useTranslation();
  const { isMobile, setOpenMobile } = useSidebar();
  const filteredTabs = tabs.filter((tab) =>
    t(tab.title).toLowerCase().includes(query.trim().toLowerCase()),
  );

  return (
    <Sidebar
      collapsible={isMobile ? 'offcanvas' : 'none'}
      className="h-full w-full shrink-0 border-b px-2 md:w-60 md:border-r md:border-b-0"
    >
      <SidebarHeader className="gap-3">
        <div>
          <p className="truncate text-lg font-semibold">
            {t('Axiom.Feature:Features')}
          </p>
          <p className="mt-0.5 truncate text-xs text-muted-foreground">
            {identifierName === 'F'
              ? t('Axiom.Feature:Set')
              : t('Axiom.Feature:Tenant')}
          </p>
        </div>

        <InputGroup>
          <InputGroupInput
            aria-label="Search features"
            placeholder={t('AxiomBase:Search')}
            value={query}
            onChange={(event) => onQueryChange(event.target.value)}
          />
          <InputGroupAddon>
            <HugeiconsIcon icon={SearchIcon} strokeWidth={2} />
          </InputGroupAddon>
        </InputGroup>
      </SidebarHeader>

      <SidebarContent className="px-2 py-1">
        {filteredTabs.length === 0 ? (
          <p className="px-2 py-1 text-muted-foreground">
            {t('AxiomBase:NoRecordFound')}
          </p>
        ) : (
          <SidebarMenu className="gap-1">
            {filteredTabs.map((tab) => (
              <SidebarMenuItem key={tab.title}>
                <SidebarMenuButton
                  type="button"
                  isActive={tab.title === activeTab}
                  aria-current={tab.title === activeTab}
                  onClick={() => {
                    onTabSelect(tab.title);
                    if (isMobile) setOpenMobile(false);
                  }}
                  className="h-10"
                >
                  {tab.icon}
                  <span>{t(tab.title)}</span>
                  {tab.badge}
                </SidebarMenuButton>
              </SidebarMenuItem>
            ))}
          </SidebarMenu>
        )}
      </SidebarContent>
    </Sidebar>
  );
}

function DialogContentHeader({ title }: { title: string }) {
  const { isMobile } = useSidebar();
  return (
    <header className="flex shrink-0 items-center border-b px-3 py-3">
      {isMobile && <SidebarTrigger />}

      <span className="text-lg">{title}</span>

      <DialogClose
        aria-label="Close features"
        render={
          <Button variant="ghost" size="icon" className="ml-auto shrink-0" />
        }
      >
        <HugeiconsIcon icon={XIcon} strokeWidth={2} />
      </DialogClose>
    </header>
  );
}
