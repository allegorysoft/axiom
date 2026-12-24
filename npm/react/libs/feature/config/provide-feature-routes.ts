import { navStore } from '@axiomframework/react-core';

export function provideFeatureRoutes() {
  const groupName = 'AxiomFeature:FeatureManagement';

  navStore.addGroup(groupName, {
    children: [
      {
        title: 'Sets',
        url: '/feature-management/sets',
      },
    ],
  });
}
