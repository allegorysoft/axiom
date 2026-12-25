import { Package2 } from '@hugeicons/core-free-icons';
import { HugeiconsIcon } from '@hugeicons/react';
import { navStore } from '@axiomframework/react-core';

export function provideFeatureRoutes() {
  const groupName = 'AxiomFeature:FeatureManagement';

  navStore.addGroup(groupName, {
    children: [
      {
        icon: <HugeiconsIcon icon={Package2} />,
        title: 'AxiomFeature:Sets',
        url: '/feature-management/sets',
      },
    ],
  });
}
