import { useEffect, useRef, useState, type ComponentProps } from 'react';
import { matchRoutes, useNavigate } from 'react-router';
import {
  Award01Icon,
  BookOpen01Icon,
  CodeIcon,
  Copy01Icon,
  CopyCheckIcon,
  File01Icon,
  Layers01Icon,
  LicenseIcon,
  PaintBoardIcon,
  Settings01Icon,
  UsersRoundIcon,
  GithubIcon,
  Tick01Icon,
} from '@hugeicons/core-free-icons';
import { HugeiconsIcon } from '@hugeicons/react';
import { getHttpClient, useLocalizer } from '@axiomframework/react-core';
import {
  AXIOM_DISCORD_URL,
  Button,
  Card,
  CardContent,
  CardDescription,
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@axiomframework/react-theme/components';
import { routes } from '../routes';

const welcomeFeatures = [
  'ModularFoundation',
  'ApplicationModules',
  'DashboardTheme',
] as const;

const overviewCards = [
  { key: 'Theme', icon: PaintBoardIcon },
  { key: 'Licensing', icon: LicenseIcon },
] as const;

const modules = [
  { key: 'Users', icon: UsersRoundIcon, to: '/identity-management/users' },
  { key: 'Roles', icon: Award01Icon, to: '/identity-management/roles' },
  { key: 'Tenants', icon: Layers01Icon, to: '/tenant-management/tenants' },
  { key: 'Audit', icon: File01Icon, to: '/audit/logs' },
] as const;

const installationUrl = 'https://axiomframework.dev/get-started/installation';
const projectCommand = 'dotnet new console -n MyAxiomApp';
const steps = [
  { key: 'Create', href: undefined, action: undefined },
  { key: 'Install', href: installationUrl, action: 'GuideAction' },
  {
    key: 'Run',
    href: `${installationUrl}#_5-create-an-application-package`,
    action: 'ReadGuide',
  },
] as const;

const features = [
  { key: 'Convention', icon: Settings01Icon },
  { key: 'Modules', icon: Layers01Icon },
  { key: 'Infrastructure', icon: CodeIcon },
] as const;

function useTranslate() {
  const culture = useLocalizer((state) => state.culture.name);
  const request = useRef<{
    culture: typeof culture;
    messages: Promise<Record<string, string> | undefined>;
  }>(undefined);
  const [copy, setCopy] = useState<{
    culture: typeof culture;
    messages: Record<string, string>;
  }>();

  useEffect(() => {
    let active = true;

    async function loadCopy() {
      try {
        if (request.current?.culture !== culture) {
          request.current = {
            culture,
            messages: getHttpClient().get<Record<string, string> | undefined>(
              `${import.meta.env.BASE_URL}i18n/home/${culture}.json`,
              { headers: { Accept: 'application/json' } },
            ),
          };
        }
        const messages = await request.current.messages;

        if (messages && active) {
          setCopy({ culture, messages });
        }
      } catch {
        // Keep using translation keys if the file cannot be loaded.
      }
    }

    void loadCopy();
    return () => {
      active = false;
    };
  }, [culture]);

  return (key: string) =>
    copy?.culture === culture ? (copy.messages[key] ?? key) : key;
}

function CopyCommand({ translate }: { translate: (key: string) => string }) {
  const [feedback, setFeedback] = useState<'Copied' | 'CopyFailed'>();

  async function copy() {
    try {
      await navigator.clipboard.writeText(projectCommand);
      setFeedback('Copied');
    } catch {
      setFeedback('CopyFailed');
    }
  }

  return (
    <div className="flex flex-wrap items-center justify-between gap-2 rounded-lg border bg-muted/40 py-1 ps-2 pe-1">
      <code className="min-w-0 break-all text-xs">{projectCommand}</code>
      <Button
        variant="ghost"
        size="icon-xs"
        aria-label={translate('Copy')}
        onClick={copy}
      >
        <HugeiconsIcon
          icon={feedback === 'Copied' ? CopyCheckIcon : Copy01Icon}
        />
      </Button>
      <span
        role="status"
        className={
          feedback === 'CopyFailed' ? 'text-sm text-destructive' : 'sr-only'
        }
      >
        {feedback && translate(feedback)}
      </span>
    </div>
  );
}

function SectionHeading({
  id,
  title,
  description,
}: {
  id: string;
  title: string;
  description: string;
}) {
  return (
    <header className="space-y-1">
      <h2 id={id} className="text-xl font-semibold tracking-tight">
        {title}
      </h2>
      <p className="text-base text-muted-foreground">{description}</p>
    </header>
  );
}

function TileIcon({
  icon,
}: {
  icon: ComponentProps<typeof HugeiconsIcon>['icon'];
}) {
  return (
    <span className="grid size-11 shrink-0 place-items-center rounded-lg bg-primary/10 text-primary">
      <HugeiconsIcon icon={icon} className="size-5" />
    </span>
  );
}

function ExternalButton({
  href,
  icon,
  variant = 'outline',
  children,
}: {
  href: string;
  icon?: ComponentProps<typeof HugeiconsIcon>['icon'];
  variant?: ComponentProps<typeof Button>['variant'];
  children: string;
}) {
  return (
    <Button
      variant={variant}
      size="lg"
      nativeButton={false}
      render={<a href={href} target="_blank" rel="noopener noreferrer" />}
    >
      {icon && <HugeiconsIcon icon={icon} data-icon="inline-start" />}
      {children}
    </Button>
  );
}

export function Component() {
  const navigate = useNavigate();
  const translate = useTranslate();

  return (
    <div className="@container p-2 @xl:p-4">
      <div className="grid gap-4 @xl:grid-cols-2 @4xl:grid-cols-4">
        <Card className="@xl:col-span-2 @4xl:col-start-1 @4xl:row-start-1">
          <CardContent className="grid flex-1 items-center gap-4 py-2 @xl:grid-cols-[minmax(0,2fr)_minmax(0,1fr)] @xl:px-6">
            <div className="min-w-0 space-y-4">
              <header className="space-y-2">
                <h1 className="text-xl font-semibold tracking-tight">
                  {translate('Title')}
                </h1>
                <p className="text-base font-medium">
                  {translate('DemoIntro')}
                </p>
              </header>
              <ul className="space-y-2 text-base text-muted-foreground">
                {welcomeFeatures.map((feature) => (
                  <li key={feature} className="flex items-start gap-2">
                    <HugeiconsIcon
                      icon={Tick01Icon}
                      className="mt-0.5 size-4 shrink-0 text-primary"
                    />
                    {translate(feature)}
                  </li>
                ))}
              </ul>
              <CardDescription className="text-base text-pretty">
                {translate('DemoDescription')}
              </CardDescription>
              <ExternalButton
                href="https://axiomframework.dev/get-started/overview"
                icon={BookOpen01Icon}
                variant="default"
              >
                Read the Docs
              </ExternalButton>
            </div>
            <div className="relative @xl:self-stretch">
              <img
                src={`${import.meta.env.BASE_URL}images/welcome-axiom.png`}
                alt=""
                width={746}
                height={400}
                className="mx-auto h-auto w-full max-w-72 @xl:absolute @xl:inset-0 @xl:h-full @xl:object-contain"
              />
            </div>
          </CardContent>
        </Card>

        <div className="contents @4xl:col-start-3 @4xl:row-span-2 @4xl:row-start-1 @4xl:grid @4xl:grid-rows-subgrid">
          <Card className="self-start @4xl:self-stretch">
            <CardContent className="flex flex-col items-start gap-4 py-2 @xl:px-6">
              <div className="flex flex-col items-start gap-3">
                <TileIcon icon={GithubIcon} />
                <h2 className="text-xl font-semibold tracking-tight">
                  {translate('OpenSourceTitle')}
                </h2>
              </div>
              <CardDescription className="space-y-2 text-base text-pretty">
                <p>{translate('OpenSourceDescription')}</p>
                <p>{translate('OpenSourceContribution')}</p>
              </CardDescription>
              <div className="flex flex-wrap gap-2">
                <ExternalButton
                  href="https://github.com/allegorysoft/axiom"
                  variant="outline"
                >
                  View on GitHub
                </ExternalButton>
                <ExternalButton href={AXIOM_DISCORD_URL} variant="outline">
                  Join Discord
                </ExternalButton>
              </div>
            </CardContent>
          </Card>
          <Card className="self-start @4xl:self-stretch">
            <CardContent className="flex flex-col items-start gap-4 py-2 @xl:px-6">
              <div className="flex flex-col items-start gap-3">
                <TileIcon icon={Layers01Icon} />
                <h2 className="text-xl font-semibold tracking-tight">
                  {translate('ModulesHeading')}
                </h2>
              </div>
              <CardDescription className="text-base text-pretty">
                {translate('ModulesDescriptionIntro')}
              </CardDescription>
              <DropdownMenu>
                <DropdownMenuTrigger
                  render={<Button variant="outline" size="lg" />}
                >
                  {translate('SeeAllModules')}
                </DropdownMenuTrigger>
                <DropdownMenuContent className="min-w-44">
                  {modules.map(({ key, icon, to }) => (
                    <DropdownMenuItem
                      key={key}
                      disabled={matchRoutes(routes.routes, to) === null}
                      onClick={() => navigate(to)}
                    >
                      <HugeiconsIcon icon={icon} />
                      {translate(`${key}Title`)}
                    </DropdownMenuItem>
                  ))}
                </DropdownMenuContent>
              </DropdownMenu>
            </CardContent>
          </Card>
        </div>

        <Card className="min-w-0 @xl:col-span-2 @4xl:col-span-1 @4xl:col-start-4 @4xl:row-span-2 @4xl:row-start-1">
          <CardContent className="flex flex-1 flex-col py-2 @xl:px-6">
            <section
              className="flex flex-1 flex-col gap-6"
              aria-labelledby="quick-start-title"
            >
              <SectionHeading
                id="quick-start-title"
                title={translate('QuickStart')}
                description={translate('QuickStartDescription')}
              />
              <ol className="flex flex-col gap-7" role="list">
                {steps.map(({ key, href, action }, index) => (
                  <li
                    key={key}
                    className="group relative flex items-start gap-3"
                  >
                    <div
                      aria-hidden="true"
                      className="flex shrink-0 self-stretch"
                    >
                      <span className="grid size-7 place-items-center rounded-lg bg-primary/10 font-semibold text-primary">
                        {index + 1}
                      </span>
                      <span className="absolute start-3.5 top-9 -bottom-5 w-px bg-border group-last:hidden" />
                    </div>
                    <div className="min-w-0 flex-1 space-y-3">
                      <div className="space-y-1">
                        <h3 className="text-base font-semibold">
                          {translate(`${key}Title`)}
                        </h3>
                        <CardDescription className="text-base">
                          {translate(`${key}Description`)}
                        </CardDescription>
                      </div>
                      {href && action ? (
                        <ExternalButton
                          href={href}
                          icon={BookOpen01Icon}
                          variant="default"
                        >
                          {translate(action)}
                        </ExternalButton>
                      ) : (
                        <CopyCommand translate={translate} />
                      )}
                    </div>
                  </li>
                ))}
              </ol>
            </section>
          </CardContent>
        </Card>

        <div className="grid gap-4 @xl:col-span-2 @xl:grid-cols-2 @4xl:col-start-1 @4xl:row-start-2">
          {overviewCards.map(({ key, icon }) => (
            <Card key={key}>
              <CardContent className="flex flex-col items-start gap-4 py-2 @xl:px-6">
                <div className="flex flex-col items-start gap-3">
                  <TileIcon icon={icon} />
                  <h2 className="text-xl font-semibold tracking-tight">
                    {translate(`${key}Title`)}
                  </h2>
                </div>
                <CardDescription className="text-base text-pretty">
                  {translate(`${key}Description`)}
                </CardDescription>
              </CardContent>
            </Card>
          ))}
        </div>
        <div className="grid gap-4 @xl:col-span-2 @3xl:grid-cols-3 @4xl:col-span-4 @4xl:row-start-3">
          {features.map(({ key, icon }) => (
            <Card key={key}>
              <CardContent className="flex flex-col items-start gap-4 py-2 @xl:px-6">
                <div className="flex flex-col items-start gap-3">
                  <TileIcon icon={icon} />
                  <h2 className="text-xl font-semibold tracking-tight">
                    {translate(`${key}Title`)}
                  </h2>
                </div>
                <CardDescription className="text-base text-pretty">
                  {translate(`${key}Description`)}
                </CardDescription>
              </CardContent>
            </Card>
          ))}
        </div>
      </div>
    </div>
  );
}
