import type { RouteObject } from 'react-router';

export function featureRoutes(): RouteObject[] {
  return [
    {
      path: '',
      children: [],
    },
    {
      path: 'sets',
      handle: { pageTitleInToolbar: true },
      lazy: () => import('./sets/sets'),
    },
  ];
}
