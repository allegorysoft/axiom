import { Outlet } from 'react-router';
import { cn } from 'cn';

import { getCookie } from '@axiomframework/react-core';

import { SidebarInset, SidebarProvider } from '../ui/sidebar';
import { Toaster } from '../ui/toast';
import {
  useColorTheme,
  useFont,
  useScale,
  useRadius,
  useTabBar,
  useContainer,
} from '../preferences/preferences-hooks';
import { AppSidebar } from '../app-sidebar/app-sidebar';
import { SettingsDialogProvider } from '../settings-dialog/settings-dialog-provider';
import { SettingsDialogHost } from '../settings-dialog/host/settings-dialog-host';

import { AppTabLayout } from './app-tab-layout';
import { Header } from './header';
import { AppBreadcrumb } from './app-breadcrumb';
import { AppRouteTitle } from './app-page-title';

export function AppLayout() {
  const state = getCookie<boolean>('sidebar_state');
  const tabBar = useTabBar();
  const container = useContainer();

  const boxed = container === 'boxed';
  const fixed = container === 'fixed';

  useColorTheme();
  useFont();
  useScale();
  useRadius();

  return (
    <SidebarProvider
      defaultOpen={state ?? true}
      className={boxed ? 'mx-auto max-w-7xl' : undefined}
    >
      <SettingsDialogProvider>
        <AppSidebar
          className={
            boxed
              ? 'data-[side=left]:left-[max(0px,calc((100%-var(--container-7xl))/2))] data-[side=right]:right-[max(0px,calc((100%-var(--container-7xl))/2))]'
              : undefined
          }
        />

        <SidebarInset
          className={cn(
            'md:peer-data-[variant=sidebar]:mx-[calc(var(--spacing)*2-1px)] md:peer-data-[variant=floating]:me-[calc(var(--spacing)*2-1px)] md:peer-data-[variant=floating]:peer-data-[state=collapsed]:me-[calc(var(--spacing)*2-3px)] md:peer-data-[variant=inset]:ms-1 md:peer-data-[variant=inset]:px-1 md:peer-data-[variant=inset]:[&>footer]:px-1.5 md:peer-data-[variant=inset]:peer-data-[state=collapsed]:ms-[calc(var(--spacing)+2px)]',
            !fixed && 'md:peer-data-[variant=inset]:[&>footer]:-mx-1',
          )}
        >
          <div
            className={cn(
              'flex w-full flex-1 flex-col',
              fixed && 'mx-auto max-w-7xl',
            )}
          >
            {tabBar === 'hidden' ? (
              <DefaultLayout />
            ) : (
              <AppTabLayout>
                <Header />
              </AppTabLayout>
            )}
          </div>

          <footer
            className={cn(
              'mb-2 shrink-0 sticky bottom-0 border-t border-border/70 px-0.5 pt-1',
              fixed && 'w-full max-w-7xl self-center',
            )}
          >
            <AppBreadcrumb />
          </footer>
        </SidebarInset>

        <SettingsDialogHost />
        <Toaster timeout={2_500} />
      </SettingsDialogProvider>
    </SidebarProvider>
  );
}

function DefaultLayout() {
  return (
    <>
      <Header />
      <div className="flex-1 m-1 mb-2 gap-3 p-2 border rounded-lg has-data-[slot=data-table]:border-x-0 has-data-[slot=data-table]:border-t-0 has-data-[slot=data-table]:border-transparent has-data-[slot=data-table]:px-0 has-data-[slot=data-table]:pt-0.75">
        <AppRouteTitle />
        <Outlet />
      </div>
    </>
  );
}
