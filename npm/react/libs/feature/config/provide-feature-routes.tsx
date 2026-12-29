import { Package2 } from '@hugeicons/core-free-icons';
import { HugeiconsIcon } from '@hugeicons/react';
import { navStore } from '@axiomframework/react-core';

export function provideFeatureRoutes() {
  const groupName = 'Axiom.Feature:FeatureManagement';

  navStore.addGroup(groupName, {
    children: [
      {
        icon: <HugeiconsIcon icon={Package2} />,
        title: 'Axiom.Feature:Sets',
        url: '/feature-management/sets',
      },
    ],
  });
}
