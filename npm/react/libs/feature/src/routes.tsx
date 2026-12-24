import type { RouteObject } from 'react-router';

export function featureRoutes(): RouteObject[] {
  return [
    {
      path: '',
      children: [],
    },
    {
      path: 'sets',
      lazy: () => import('./sets/components/sets'),
    },
  ];
}
